#!/usr/bin/env python3
"""
One-command refresh of EF Core scaffolded entities.
- Adds LinqToDB.Mapping.Table
- Adds LinqToDB.Mapping.Column to all scalar properties (no duplicates)
- Implements IEntity interface
- Removes OnConfiguring from DbContext
"""

import json, os, re, subprocess, sys
from datetime import datetime

# --------------- CONFIGURATION ---------------
ENTITIES_DIR = "src/RuleEngine.Data/Entities"
CONTEXT_FILE = "src/RuleEngine.Data/Context/RuleEngineDbContext.cs"
PROJECT = "src/RuleEngine.Data"
APP_SETTINGS_PATH = "samples/RuleEngine.Samples.Console/appsettings.json"

TABLE_MAP = {
    "EngineType": "EngineTypes",
    "OutputType": "OutputTypes",
    "SourceType": "SourceTypes",
    "ExpressionCategory": "ExpressionCategories",
    "Expression": "Expressions",
    "ExpressionParameter": "ExpressionParameters",
    "ExpressionDependency": "ExpressionDependencies",
    "ExpressionVersionHistory": "ExpressionVersionHistory",
    "GlobalConstant": "GlobalConstants",
    "RuleAssociation": "RuleAssociations",
    "ExecutionWorkflow": "ExecutionWorkflows",
    "WorkflowExpressionAssociation": "WorkflowExpressionAssociations",
}

# --------------- LOGGING ---------------
def log(msg):
    print(f"[{datetime.now().strftime('%H:%M:%S')}] {msg}")

# --------------- CONNECTION STRING ---------------
def get_connection_string():
    if not os.path.exists(APP_SETTINGS_PATH):
        log(f"❌ ERROR: {APP_SETTINGS_PATH} not found.")
        sys.exit(1)
    with open(APP_SETTINGS_PATH, "r") as f:
        config = json.load(f)
    conn = config.get("ConnectionStrings", {}).get("RuleEngineDb")
    if not conn:
        log("❌ ERROR: ConnectionStrings.RuleEngineDb missing in appsettings.json.")
        sys.exit(1)
    log("✅ Loaded connection string")
    return conn

# --------------- SCAFFOLD ---------------
def run_scaffold(connection_string):
    cmd = [
        "dotnet", "ef", "dbcontext", "scaffold", connection_string,
        "Microsoft.EntityFrameworkCore.SqlServer",
        "--project", PROJECT,
        "--output-dir", "Entities",
        "--context-dir", "Context",
        "--context", "RuleEngineDbContext",
        "--data-annotations", "--force", "--no-build"
    ]
    log("Running scaffold...")
    result = subprocess.run(cmd, capture_output=False)
    if result.returncode != 0:
        log("❌ Scaffold failed."); sys.exit(1)
    log("✅ Scaffold done.\n")

# --------------- HELPERS ---------------
def ensure_ientity_interface(entities_dir):
    path = os.path.join(entities_dir, "IEntity.cs")
    if not os.path.exists(path):
        with open(path, "w") as f:
            f.write("namespace RuleEngine.Data.Entities;\n\npublic interface IEntity\n{\n    int Id { get; set; }\n}\n")
        log("Created IEntity.cs")

def is_scalar_property(line: str) -> bool:
    """Returns True if the line declares a scalar (non-virtual, non-collection) property."""
    stripped = line.strip()
    if not stripped.startswith("public "):
        return False
    if " virtual " in stripped:
        return False
    if "ICollection<" in stripped or "IEnumerable<" in stripped:
        return False
    # Exclude navigation properties (single related entity) – they have the type of an entity class.
    # Simple check: if the type name appears in TABLE_MAP keys (i.e., is an entity class), skip.
    # We'll do this by checking the property type against the keys of TABLE_MAP.
    # We can extract the type name (the word before the property name).
    # Example: "public Expression Expression { get; set; }"
    # This is tricky, but we'll rely on the fact that scaffolded navigation properties are marked [ForeignKey] or [InverseProperty], so we can skip lines that have those attributes in preceding lines? 
    # For simplicity, we'll add [Column] to all public properties that are not virtual, not collection. 
    # That may erroneously add [Column] to navigation properties (single entity), but that's harmless because linq2db will ignore it if the property is a navigation. 
    # Actually, adding [Column] to a navigation property could cause issues. Better to skip properties that are reference types that are known entities.
    # We'll check if the property type matches any of the class names in TABLE_MAP (case-sensitive). 
    # Extract type and property name using regex: public <type> <name> { get; set; }
    m = re.match(r'public\s+(\S+)\s+(\w+)\s*\{', stripped)
    if not m:
        return False
    prop_type = m.group(1).rstrip('?')  # remove nullable marker
    if prop_type in TABLE_MAP:
        return False   # skip navigation properties
    return True

def add_column_attributes(lines):
    """Insert [LinqToDB.Mapping.Column] before each scalar property, unless already present."""
    new_lines = []
    i = 0
    while i < len(lines):
        line = lines[i]
        if is_scalar_property(line):
            # Check if one of the previous significant (non-blank) lines already contains a [Column] attribute
            has_column = False
            j = i - 1
            while j >= 0 and lines[j].strip() == "":
                j -= 1
            if j >= 0 and ("[Column" in lines[j] or "[LinqToDB.Mapping.Column" in lines[j]):
                has_column = True
            if not has_column:
                indent = len(line) - len(line.lstrip())
                new_lines.append(" " * indent + "[LinqToDB.Mapping.Column]\n")
        new_lines.append(line)
        i += 1
    return new_lines

def process_entity_file(filepath, class_name, table_name):
    with open(filepath, "r") as f:
        lines = f.readlines()

    modified = False

    # 1) using LinqToDB.Mapping
    if not any("using LinqToDB.Mapping;" in line for line in lines):
        inserted = False
        for i, line in enumerate(lines):
            if line.strip().startswith("using "):
                lines.insert(i + 1, "using LinqToDB.Mapping;\n")
                inserted = True; break
        if not inserted: lines.insert(0, "using LinqToDB.Mapping;\n")
        modified = True; log("  Added using LinqToDB.Mapping")

    # 2) [Table]
    desired_attr = f'[LinqToDB.Mapping.Table("{table_name}")]'
    if not any(desired_attr in line for line in lines):
        # Remove any existing unqualified [Table] or duplicate
        new_lines = []
        for line in lines:
            if line.strip() == f'[Table("{table_name}")]' or desired_attr in line.strip():
                continue
            new_lines.append(line)
        lines = new_lines
        class_re = re.compile(r'^(\s*)(public partial class ' + re.escape(class_name) + r')(?:\s*:.*)?$')
        for i, line in enumerate(lines):
            m = class_re.match(line)
            if m:
                indent = m.group(1)
                lines.insert(i, f"{indent}{desired_attr}\n")
                modified = True; log(f"  Added {desired_attr}")
                break
        else:
            log(f"  WARNING: Could not find class declaration for {class_name}")

    # 3) : IEntity
    class_re_iface = re.compile(r'^(\s*public partial class ' + re.escape(class_name) + r')(\s*:.*)?$')
    for i, line in enumerate(lines):
        if ": IEntity" in line:
            break
        m = class_re_iface.match(line)
        if m:
            before = m.group(1)
            after = m.group(2) or ""   # <-- fix for NoneType
            if ":" not in after:
                lines[i] = f"{before} : IEntity\n"
                modified = True; log(f"  Added : IEntity to {class_name}")
            else:
                log("  Class already has inheritance, skipping : IEntity")
            break

    if modified:
        with open(filepath, "w") as f:
            f.writelines(lines)

    # Now add [Column] attributes (separate pass)
    with open(filepath, "r") as f:
        lines = f.readlines()
    new_lines = add_column_attributes(lines)
    if new_lines != lines:
        with open(filepath, "w") as f:
            f.writelines(new_lines)
        log("  Added [Column] attributes to scalar properties")

def process_context_file(context_path):
    if not os.path.exists(context_path):
        log("⚠️  Context file not found"); return
    with open(context_path, "r") as f:
        lines = f.readlines()
    start_re = re.compile(r'^\s*protected\s+override\s+void\s+OnConfiguring')
    inside = False; new_lines = []; removed = False
    for line in lines:
        if not inside:
            if start_re.match(line): inside = True; removed = True; continue
            new_lines.append(line)
        elif line.strip().endswith(";") or line.strip().endswith("}"):
            inside = False; continue
    if removed:
        with open(context_path, "w") as f: f.writelines(new_lines)
        log("✅ Removed OnConfiguring")
    else:
        log("⚠️  OnConfiguring not found")

def main():
    log("Starting entity refresh...")
    conn = get_connection_string()
    run_scaffold(conn)
    ensure_ientity_interface(ENTITIES_DIR)

    for fn in os.listdir(ENTITIES_DIR):
        if fn == "IEntity.cs" or not fn.endswith(".cs"): continue
        class_name = fn[:-3]
        table_name = TABLE_MAP.get(class_name)
        if not table_name:
            log(f"⚠️  Skipping {fn} (no table mapping)"); continue
        filepath = os.path.join(ENTITIES_DIR, fn)
        log(f"Processing entity {fn}...")
        process_entity_file(filepath, class_name, table_name)

    log("Processing DbContext...")
    process_context_file(CONTEXT_FILE)
    log("🎉 All done. Now build and run.")

if __name__ == "__main__":
    main()
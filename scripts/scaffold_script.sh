
# 2. Scaffold with --no-build to skip the broken compilation
dotnet ef dbcontext scaffold "Data Source=localhost,1433;Initial Catalog=RuleEngineDb;User ID=sa;Password=root@1234;Pooling=False;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Authentication=SqlPassword;Application Name=vscode-mssql;Connect Retry Count=1;Connect Retry Interval=10;Command Timeout=30" \
    Microsoft.EntityFrameworkCore.SqlServer \
    --project src/RuleEngine.Data \
    --output-dir Entities \
    --context-dir Context \
    --context RuleEngineDbContext \
    --data-annotations \
    --force \
    --no-build
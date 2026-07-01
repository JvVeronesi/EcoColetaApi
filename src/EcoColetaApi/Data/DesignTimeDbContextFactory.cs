using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EcoColetaApi.Data;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<EcoColetaDbContext>
{
    public EcoColetaDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "User Id=SEU_RM;Password=SUA_SENHA;Data Source=oracle.fiap.com.br:1521/ORCL;";

        var options = new DbContextOptionsBuilder<EcoColetaDbContext>()
            .UseOracle(connectionString)
            .Options;

        return new EcoColetaDbContext(options);
    }
}

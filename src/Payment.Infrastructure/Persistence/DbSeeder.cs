using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Infrastructure.Persistence;

namespace Payment.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        if (!await context.Cities.AnyAsync())
        {
            var istanbul = City.Create("34", "İstanbul");
            var ankara = City.Create("06", "Ankara");
            var izmir = City.Create("35", "İzmir");
            await context.Cities.AddRangeAsync(istanbul, ankara, izmir);
            await context.SaveChangesAsync();
        }

        // 0. Seed Merchant
        if (!await context.Merchants.AnyAsync())
        {
            var merchant = new Merchant("Test Merchant", "1234567890", false, "Test Merchant A.S.");
            await context.Merchants.AddAsync(merchant);
            await context.SaveChangesAsync();
            System.Console.WriteLine($"[SEED-MERCHANT-ID] {merchant.Id}");
        }

        if (await context.Banks.AnyAsync())
            return;

        // 1. Seed Banks
        var isBank = new Bank("0064", "IS BANKASI", null, true);
        var akbank = new Bank("0046", "AKBANK", null, true);
        var garanti = new Bank("0062", "GARANTI", null, true);
        var ykb = new Bank("0067", "YAPI KREDI", null, true);
        var halkbank = new Bank("0012", "HALKBANK", null, true);
        var ziraat = new Bank("0010", "ZIRAAT", null, true);
        var vakifbank = new Bank("0015", "VAKIFBANK", null, true);
        var finansbank = new Bank("0111", "FINANSBANK", null, true);
        var denizbank = new Bank("0134", "DENIZBANK", null, true);
        var anadolubank = new Bank("0135", "ANADOLUBANK", null, true);
        var teb = new Bank("0032", "TEB", null, true);

        var banks = new List<Bank> { isBank, akbank, garanti, ykb, halkbank, ziraat, vakifbank, finansbank, denizbank, anadolubank, teb };
        await context.Banks.AddRangeAsync(banks);
        await context.SaveChangesAsync();

        // 2. Seed Connectors
        var nestpayConn = new Connector(garanti.Id, "Nestpay", ConnectorType.Nestpay, true); 
        var isConn = new Connector(isBank.Id, "IsBank", ConnectorType.IsBankVPOS, true);
        var akConn = new Connector(akbank.Id, "Akbank", ConnectorType.Akbank, true);
        var vakifConn = new Connector(vakifbank.Id, "Vakifbank", ConnectorType.Vakifbank, true);
        var halkConn = new Connector(halkbank.Id, "Halkbank", ConnectorType.Halkbank, true);
        var denizConn = new Connector(denizbank.Id, "DenizBank", ConnectorType.DenizBankVPOS, true);
        var anadoluConn = new Connector(anadolubank.Id, "Anadolubank", ConnectorType.Anadolubank, true);

        var connectors = new List<Connector> { nestpayConn, isConn, akConn, vakifConn, halkConn, denizConn, anadoluConn };
        await context.Connectors.AddRangeAsync(connectors);
        await context.SaveChangesAsync();

        // 3. Seed Configurations
        var configs = new List<ConnectorConfiguration>();

        // Nestpay Config
        configs.Add(new ConnectorConfiguration(
            nestpayConn.Id, "Nestpay Test", ConnectorMode.Test, 
            username: "test_user", password: "test_password", terminalId: "test_terminal", storeId: "test_store",
            extraCredentials: JsonSerializer.Serialize(new { endpointUrl = "https://entegrasyon.asseco-see.com.tr/fim/api" })));

        // IsBank Config
        configs.Add(new ConnectorConfiguration(
            isConn.Id, "IsBank Test", ConnectorMode.Test,
            username: "is_user", password: "is_password", terminalId: "7000679", storeId: "7000679",
            extraCredentials: JsonSerializer.Serialize(new { endpointUrl = "https://spos.isbank.com.tr/fim/api" })));

        // Akbank Config
        configs.Add(new ConnectorConfiguration(
            akConn.Id, "Akbank Test", ConnectorMode.Test,
            username: "ak_user", password: "ak_password", terminalId: "ak_term", storeId: "ak_store",
            extraCredentials: JsonSerializer.Serialize(new { endpointUrl = "https://www.sanalakpos.com/fim/api" })));

        // Vakifbank Config
        configs.Add(new ConnectorConfiguration(
            vakifConn.Id, "Vakifbank Test", ConnectorMode.Test,
            username: "vakif_user", password: "vakif_password", terminalId: "vakif_term", storeId: "vakif_store",
            extraCredentials: JsonSerializer.Serialize(new { endpointUrl = "https://onlineodeme.vakifbank.com.tr:4443/VposService/v3/Vposreq.aspx" })));

        // Halkbank Config
        configs.Add(new ConnectorConfiguration(
            halkConn.Id, "Halkbank Test", ConnectorMode.Test,
            username: "500122012api", password: "TestTest1234.", terminalId: "500100000", storeId: "500100000",
            extraCredentials: JsonSerializer.Serialize(new { endpointUrl = "https://entegrasyon.asseco-see.com.tr/fim/api" })));

        // DenizBank Config
        configs.Add(new ConnectorConfiguration(
            denizConn.Id, "DenizBank Test", ConnectorMode.Test,
            username: "deniz_user", password: "deniz_password", terminalId: "deniz_term", storeId: "deniz_store",
            extraCredentials: JsonSerializer.Serialize(new { endpointUrl = "https://sanalpos.denizbank.com.tr/fim/api" })));

        // Anadolubank Config
        configs.Add(new ConnectorConfiguration(
            anadoluConn.Id, "Anadolubank Test", ConnectorMode.Test,
            username: "anadolu_user", password: "anadolu_password", terminalId: "anadolu_term", storeId: "anadolu_store",
            extraCredentials: JsonSerializer.Serialize(new { endpointUrl = "https://sanalpos.anadolubank.com.tr/fim/api" })));

        await context.ConnectorConfigurations.AddRangeAsync(configs);
        await context.SaveChangesAsync();
        
        // 4. Seed Routing Rules
        var nestpayConfig = configs.First(c => c.ConnectorId == nestpayConn.Id);
        var halkConfig = configs.First(c => c.ConnectorId == halkConn.Id);
        
        var rule1 = RoutingRule.Create(
            "Default Nestpay Rule", 2, nestpayConfig.Id, "{\"BinNumber\": \"555555\"}");
            
        var rule2 = RoutingRule.Create(
            "Halkbank Test Rule", 1, halkConfig.Id, "{\"binNumber\": \"450799\"}");

        await context.RoutingRules.AddRangeAsync(rule1, rule2);
        await context.SaveChangesAsync();
    }
}

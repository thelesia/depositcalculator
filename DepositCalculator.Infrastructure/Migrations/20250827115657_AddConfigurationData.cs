using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DepositCalculator.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddConfigurationData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                    SET IDENTITY_INSERT Currencies ON;
                    INSERT INTO Currencies (Id, Name, Code, NumberCode) VALUES (1, 'Ukrainian Hryvnia', 'UAH', 980);
                    INSERT INTO Currencies (Id, Name, Code, NumberCode) VALUES (2, 'US Dollar', 'USD', 840);
                    INSERT INTO Currencies (Id, Name, Code, NumberCode) VALUES (3, 'Euro', 'EUR', 978);
                    SET IDENTITY_INSERT Currencies OFF;
                ");

            migrationBuilder.Sql(@"
                    SET IDENTITY_INSERT InterestPaymentMethods ON;
                    INSERT INTO InterestPaymentMethods (Id, DisplayName) VALUES (1, 'Capitalization');
                    INSERT INTO InterestPaymentMethods (Id, DisplayName) VALUES (2, 'Monthly payout');
                    SET IDENTITY_INSERT InterestPaymentMethods OFF;
                ");

            migrationBuilder.Sql(@"
                    SET IDENTITY_INSERT LimitSettings ON;
                    INSERT INTO LimitSettings (Id, CurrecyId, MinAmout, MaxAmount, MinMonthsCount, MaxMonthsCount, InterestRate) 
                            VALUES (1, 1, 5, 100000, 1, 36, 12);
                    INSERT INTO LimitSettings (Id, CurrecyId, MinAmout, MaxAmount, MinMonthsCount, MaxMonthsCount, InterestRate) 
                            VALUES (2, 2, 50, 50000, 3, 36, 3);
                    INSERT INTO LimitSettings (Id, CurrecyId, MinAmout, MaxAmount, MinMonthsCount, MaxMonthsCount, InterestRate) 
                            VALUES (3, 3, 10, 10000, 3, 36, 5);
                    SET IDENTITY_INSERT LimitSettings OFF;
                ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                    DELETE FROM Currencies WHERE Id IN (1, 2, 3);
                ");

            migrationBuilder.Sql(@"
                    DELETE FROM InterestPaymentMethods WHERE Id IN (1, 2);
                ");

            migrationBuilder.Sql(@"
                    DELETE FROM LimitSettings WHERE Id IN (1, 2, 3);
                ");
        }
    }
}

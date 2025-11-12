using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FrozenApi.Migrations
{
    /// <inheritdoc />
    public partial class AddAlertsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE TABLE IF NOT EXISTS Alerts (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Type TEXT NOT NULL,
                    Title TEXT NOT NULL,
                    Message TEXT,
                    Severity TEXT NOT NULL DEFAULT 'Medium',
                    CreatedAt TEXT NOT NULL,
                    IsRead INTEGER NOT NULL DEFAULT 0,
                    IsResolved INTEGER NOT NULL DEFAULT 0,
                    ResolvedBy INTEGER,
                    ResolvedAt TEXT,
                    Metadata TEXT,
                    ReadAt TEXT,
                    FOREIGN KEY (ResolvedBy) REFERENCES Users(Id)
                );
            ");

            migrationBuilder.Sql(@"
                CREATE INDEX IF NOT EXISTS IX_Alerts_Type ON Alerts(Type);
            ");

            migrationBuilder.Sql(@"
                CREATE INDEX IF NOT EXISTS IX_Alerts_IsRead ON Alerts(IsRead);
            ");

            migrationBuilder.Sql(@"
                CREATE INDEX IF NOT EXISTS IX_Alerts_IsResolved ON Alerts(IsResolved);
            ");

            migrationBuilder.Sql(@"
                CREATE INDEX IF NOT EXISTS IX_Alerts_CreatedAt ON Alerts(CreatedAt);
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP TABLE IF EXISTS Alerts;");
        }
    }
}


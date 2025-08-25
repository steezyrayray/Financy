namespace Financy.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Version2 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Categories", "HexColor", c => c.String());
            AddColumn("dbo.Transactions", "IsIncome", c => c.Boolean(nullable: false));
            AddColumn("dbo.Transactions", "Date", c => c.DateTime(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Transactions", "Date");
            DropColumn("dbo.Transactions", "IsIncome");
            DropColumn("dbo.Categories", "HexColor");
        }
    }
}

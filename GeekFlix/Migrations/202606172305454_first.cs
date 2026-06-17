namespace GeekFlix.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class first : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Packages",
                c => new
                    {
                        Package_ID = c.Int(nullable: false, identity: true),
                        Package_Name = c.String(),
                    })
                .PrimaryKey(t => t.Package_ID);
            
            CreateTable(
                "dbo.Subscribers",
                c => new
                    {
                        Subscriber_ID = c.String(nullable: false, maxLength: 13),
                        Subscriber_Name = c.String(nullable: false),
                        Subscriber_Email = c.String(nullable: false),
                        MonthsSubcribed = c.Int(nullable: false),
                        SubscriptionFee = c.Double(nullable: false),
                        Package_ID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Subscriber_ID)
                .ForeignKey("dbo.Packages", t => t.Package_ID, cascadeDelete: true)
                .Index(t => t.Package_ID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Subscribers", "Package_ID", "dbo.Packages");
            DropIndex("dbo.Subscribers", new[] { "Package_ID" });
            DropTable("dbo.Subscribers");
            DropTable("dbo.Packages");
        }
    }
}

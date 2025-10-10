namespace DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FavoriteDB : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Favorites",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FavoritedDate = c.DateTime(nullable: false),
                        ClientId = c.Int(nullable: false),
                        PropertyId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Clients", t => t.ClientId, cascadeDelete: true)
                .ForeignKey("dbo.Properties", t => t.PropertyId, cascadeDelete: true)
                .Index(t => t.ClientId)
                .Index(t => t.PropertyId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Favorites", "PropertyId", "dbo.Properties");
            DropForeignKey("dbo.Favorites", "ClientId", "dbo.Clients");
            DropIndex("dbo.Favorites", new[] { "PropertyId" });
            DropIndex("dbo.Favorites", new[] { "ClientId" });
            DropTable("dbo.Favorites");
        }
    }
}

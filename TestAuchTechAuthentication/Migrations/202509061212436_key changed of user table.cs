namespace TestAuchTechAuthentication.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class keychangedofusertable : DbMigration
    {
        public override void Up()
        {
            DropPrimaryKey("dbo.Users");
            AlterColumn("dbo.Users", "Email", c => c.String(nullable: false, maxLength: 128));
            AddPrimaryKey("dbo.Users", "Email");
        }
        
        public override void Down()
        {
            DropPrimaryKey("dbo.Users");
            AlterColumn("dbo.Users", "Email", c => c.String());
            AddPrimaryKey("dbo.Users", "Id");
        }
    }
}

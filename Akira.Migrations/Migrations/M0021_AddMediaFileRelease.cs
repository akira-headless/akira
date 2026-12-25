using FluentMigrator;

namespace Akira.Migrations.Migrations;

[Migration(21)]
public class M0021_AddMediaFileRelease : Migration
{
    public override void Up()
    {
        foreach (var column in new[] { "release_name", "release_group" })
        {
            if (!Schema.Table("media_files").Column(column).Exists())
            {
                Alter.Table("media_files").AddColumn(column).AsCustom("TEXT").Nullable();
            }
        }
    }

    public override void Down()
    {
        Delete.Column("release_name").Column("release_group").FromTable("media_files");
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Matrimony.Identity.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddChatPermissions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "identity",
                table: "Permissions",
                columns: new[] { "Id", "Action", "Code", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "Description", "IsActive", "IsDeleted", "IsHighPrivilege", "IsSystemPermission", "ModuleCode", "Name", "Resource", "UpdatedBy", "UpdatedOn" },
                values: new object[,]
                {
                    { new Guid("082bbaf8-0478-c590-096a-cc8ed32de229"), "VIEW", "CHAT.AUDIT.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See conversation status history.", true, false, true, true, "CHAT", "View chat audit", "AUDIT", null, null },
                    { new Guid("1b5821ec-fe6d-cb87-b696-bc636676651c"), "MANAGE", "CHAT.CONFIG.MANAGE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Change chat limits and retention.", true, false, true, true, "CHAT", "Configure chat", "CONFIG", null, null },
                    { new Guid("38edf306-905e-00d6-45db-f59b2ddf067a"), "READ", "CHAT.MESSAGE.READ", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Read messages and mark them read.", true, false, false, true, "CHAT", "Read messages", "MESSAGE", null, null },
                    { new Guid("43b15ddd-ca33-4fb6-d85a-9c0b1205e282"), "CREATE", "CHAT.REPORT.CREATE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Report a conversation or message.", true, false, false, true, "CHAT", "Report conversations", "REPORT", null, null },
                    { new Guid("48085f0d-fe5f-61d9-f4d9-938923d3c6e6"), "ARCHIVE", "CHAT.CONVERSATION.ARCHIVE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Archive and pin your conversations.", true, false, false, true, "CHAT", "Archive conversations", "CONVERSATION", null, null },
                    { new Guid("4caffaa8-62a3-7ed4-e7db-64db227a3a6e"), "DOWNLOAD", "CHAT.ATTACHMENT.DOWNLOAD", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Open attachments in your conversations.", true, false, false, true, "CHAT", "Download attachments", "ATTACHMENT", null, null },
                    { new Guid("58e86ea9-2060-dda3-b08a-f325a0d3c135"), "DELETE", "CHAT.MESSAGE.DELETE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Delete your messages.", true, false, false, true, "CHAT", "Delete messages", "MESSAGE", null, null },
                    { new Guid("606e124e-77b4-982c-b656-29a03aac5c85"), "SEND", "CHAT.MESSAGE.SEND", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Send chat messages.", true, false, false, true, "CHAT", "Send messages", "MESSAGE", null, null },
                    { new Guid("7681e284-590f-bef8-91b1-e3be5cc219be"), "EDIT", "CHAT.MESSAGE.EDIT", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Edit your messages shortly after sending.", true, false, false, true, "CHAT", "Edit messages", "MESSAGE", null, null },
                    { new Guid("9462ea32-be93-22bc-016f-80167f000607"), "MANAGE", "CHAT.MODERATION.MANAGE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Suspend or close reported conversations.", true, false, true, true, "CHAT", "Moderate chats", "MODERATION", null, null },
                    { new Guid("9a3acb3e-135a-eaa6-bb3e-dca097c28ab0"), "CREATE", "CHAT.CONVERSATION.CREATE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Start a conversation after mutual interest.", true, false, false, true, "CHAT", "Start conversations", "CONVERSATION", null, null },
                    { new Guid("b9d422bb-95ab-cb91-201f-d8ff3d9a8b62"), "UPLOAD", "CHAT.ATTACHMENT.UPLOAD", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Send photos and documents in chat.", true, false, false, true, "CHAT", "Upload attachments", "ATTACHMENT", null, null },
                    { new Guid("baa6bc75-5fd2-cb34-0d93-3ae60fcefb57"), "MUTE", "CHAT.CONVERSATION.MUTE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Mute and unmute your conversations.", true, false, false, true, "CHAT", "Mute conversations", "CONVERSATION", null, null },
                    { new Guid("bccf4d92-f172-864f-d228-0b93e9b8ef81"), "VIEW", "CHAT.MODERATION.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See reported messages through a moderation case.", true, false, true, true, "CHAT", "View reported chats", "MODERATION", null, null },
                    { new Guid("d4f155b4-b294-dd7f-b52d-cb9e97fdb297"), "VIEW", "CHAT.CONVERSATION.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See your conversations.", true, false, false, true, "CHAT", "View conversations", "CONVERSATION", null, null }
                });

            migrationBuilder.InsertData(
                schema: "identity",
                table: "RolePermissions",
                columns: new[] { "Id", "AssignedByUserId", "AssignedOn", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "IsDeleted", "PermissionId", "RoleId", "UpdatedBy", "UpdatedOn" },
                values: new object[,]
                {
                    { new Guid("0caef557-4945-7df6-1585-2542080055f3"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("606e124e-77b4-982c-b656-29a03aac5c85"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("12f9fec5-720e-baa9-4f5a-bcba8d00202e"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("b9d422bb-95ab-cb91-201f-d8ff3d9a8b62"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("1508b129-9093-0099-a2b0-d0f0c6c5c621"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("d4f155b4-b294-dd7f-b52d-cb9e97fdb297"), new Guid("48a9a682-24d0-445f-796c-061bda42683c"), null, null },
                    { new Guid("213f9cc5-f991-cc51-04ef-4dc99a2956d2"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("38edf306-905e-00d6-45db-f59b2ddf067a"), new Guid("48a9a682-24d0-445f-796c-061bda42683c"), null, null },
                    { new Guid("239f6630-2517-dde0-d9cb-62a6511eb117"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("baa6bc75-5fd2-cb34-0d93-3ae60fcefb57"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("4eba4702-3b30-a9cc-6580-fc3cf5ee6082"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("d4f155b4-b294-dd7f-b52d-cb9e97fdb297"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("6030f5cc-77ce-1d9c-d59f-ad4ba89cc5ea"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("082bbaf8-0478-c590-096a-cc8ed32de229"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("622e143e-6425-8f9a-67e9-c8b82eea9284"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("9a3acb3e-135a-eaa6-bb3e-dca097c28ab0"), new Guid("48a9a682-24d0-445f-796c-061bda42683c"), null, null },
                    { new Guid("66c4713b-7530-0118-3986-1373d1d563c2"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("58e86ea9-2060-dda3-b08a-f325a0d3c135"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("67fc1c99-cc44-5aaf-f5ef-1a45ccbcd6de"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("7681e284-590f-bef8-91b1-e3be5cc219be"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("75d370f7-6dfd-5c09-1d9e-fdbf189f65e3"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("bccf4d92-f172-864f-d228-0b93e9b8ef81"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("7f05a4b1-3c26-fdef-eeaa-2ce5acc3e96a"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("38edf306-905e-00d6-45db-f59b2ddf067a"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("85e1775c-dff5-23bd-1410-cf83f1a0f549"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("9a3acb3e-135a-eaa6-bb3e-dca097c28ab0"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("876cbab2-fd83-ac0e-0f68-3e7c4c18f763"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("43b15ddd-ca33-4fb6-d85a-9c0b1205e282"), new Guid("48a9a682-24d0-445f-796c-061bda42683c"), null, null },
                    { new Guid("88c74272-ef0b-30ed-97c3-738f065be074"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("4caffaa8-62a3-7ed4-e7db-64db227a3a6e"), new Guid("48a9a682-24d0-445f-796c-061bda42683c"), null, null },
                    { new Guid("94bedf68-102b-0254-bf86-a22fe5251535"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("48085f0d-fe5f-61d9-f4d9-938923d3c6e6"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("a0e8e699-e009-9f3e-ed3a-3b36d9992f47"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("b9d422bb-95ab-cb91-201f-d8ff3d9a8b62"), new Guid("48a9a682-24d0-445f-796c-061bda42683c"), null, null },
                    { new Guid("af191ad9-8689-7f62-a73e-ce68bc39a0e9"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("606e124e-77b4-982c-b656-29a03aac5c85"), new Guid("48a9a682-24d0-445f-796c-061bda42683c"), null, null },
                    { new Guid("b696e4b4-6a25-2b5d-5b53-71cb26ea03b9"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("58e86ea9-2060-dda3-b08a-f325a0d3c135"), new Guid("48a9a682-24d0-445f-796c-061bda42683c"), null, null },
                    { new Guid("c0fc084c-2451-6206-146a-8cec21d2b01e"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("43b15ddd-ca33-4fb6-d85a-9c0b1205e282"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("c8f0992b-9028-3e11-e024-492b71a4dfe8"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("48085f0d-fe5f-61d9-f4d9-938923d3c6e6"), new Guid("48a9a682-24d0-445f-796c-061bda42683c"), null, null },
                    { new Guid("da152e61-33bc-23ef-2eb3-b12c951592b6"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("7681e284-590f-bef8-91b1-e3be5cc219be"), new Guid("48a9a682-24d0-445f-796c-061bda42683c"), null, null },
                    { new Guid("eba93458-e6f0-6aea-51f4-d82b50ff029b"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("1b5821ec-fe6d-cb87-b696-bc636676651c"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("f0ba301d-a25f-a3c1-ad27-5d17f8363b2d"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("4caffaa8-62a3-7ed4-e7db-64db227a3a6e"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("f2e77b5c-0b8c-5f3a-6477-ae65d81dcf02"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("9462ea32-be93-22bc-016f-80167f000607"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("f65be27d-2d71-4d3f-1a20-ff73fa9c30ec"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("baa6bc75-5fd2-cb34-0d93-3ae60fcefb57"), new Guid("48a9a682-24d0-445f-796c-061bda42683c"), null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("082bbaf8-0478-c590-096a-cc8ed32de229"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("1b5821ec-fe6d-cb87-b696-bc636676651c"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("38edf306-905e-00d6-45db-f59b2ddf067a"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("43b15ddd-ca33-4fb6-d85a-9c0b1205e282"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("48085f0d-fe5f-61d9-f4d9-938923d3c6e6"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("4caffaa8-62a3-7ed4-e7db-64db227a3a6e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("58e86ea9-2060-dda3-b08a-f325a0d3c135"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("606e124e-77b4-982c-b656-29a03aac5c85"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("7681e284-590f-bef8-91b1-e3be5cc219be"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("9462ea32-be93-22bc-016f-80167f000607"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("9a3acb3e-135a-eaa6-bb3e-dca097c28ab0"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d422bb-95ab-cb91-201f-d8ff3d9a8b62"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("baa6bc75-5fd2-cb34-0d93-3ae60fcefb57"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("bccf4d92-f172-864f-d228-0b93e9b8ef81"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("d4f155b4-b294-dd7f-b52d-cb9e97fdb297"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("0caef557-4945-7df6-1585-2542080055f3"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("12f9fec5-720e-baa9-4f5a-bcba8d00202e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("1508b129-9093-0099-a2b0-d0f0c6c5c621"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("213f9cc5-f991-cc51-04ef-4dc99a2956d2"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("239f6630-2517-dde0-d9cb-62a6511eb117"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("4eba4702-3b30-a9cc-6580-fc3cf5ee6082"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("6030f5cc-77ce-1d9c-d59f-ad4ba89cc5ea"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("622e143e-6425-8f9a-67e9-c8b82eea9284"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("66c4713b-7530-0118-3986-1373d1d563c2"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("67fc1c99-cc44-5aaf-f5ef-1a45ccbcd6de"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("75d370f7-6dfd-5c09-1d9e-fdbf189f65e3"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("7f05a4b1-3c26-fdef-eeaa-2ce5acc3e96a"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("85e1775c-dff5-23bd-1410-cf83f1a0f549"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("876cbab2-fd83-ac0e-0f68-3e7c4c18f763"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("88c74272-ef0b-30ed-97c3-738f065be074"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("94bedf68-102b-0254-bf86-a22fe5251535"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("a0e8e699-e009-9f3e-ed3a-3b36d9992f47"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("af191ad9-8689-7f62-a73e-ce68bc39a0e9"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b696e4b4-6a25-2b5d-5b53-71cb26ea03b9"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("c0fc084c-2451-6206-146a-8cec21d2b01e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("c8f0992b-9028-3e11-e024-492b71a4dfe8"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("da152e61-33bc-23ef-2eb3-b12c951592b6"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("eba93458-e6f0-6aea-51f4-d82b50ff029b"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("f0ba301d-a25f-a3c1-ad27-5d17f8363b2d"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("f2e77b5c-0b8c-5f3a-6477-ae65d81dcf02"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("f65be27d-2d71-4d3f-1a20-ff73fa9c30ec"));
        }
    }
}

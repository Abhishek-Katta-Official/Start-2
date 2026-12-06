using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Matrimony.Identity.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCommercePermissions : Migration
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
                    { new Guid("079f95c1-81e6-3ecb-2bfd-69e8edc0d15f"), "VIEW", "SUBSCRIPTION.ADMIN.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See every subscription on the platform.", true, false, false, true, "SUBSCRIPTION", "View all subscriptions", "ADMIN", null, null },
                    { new Guid("09f85cbb-05cd-09e7-8833-69a2860257bd"), "PAUSE", "SUBSCRIPTION.PAUSE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Pause a subscription where the plan allows it.", true, false, false, true, "SUBSCRIPTION", "Pause subscriptions", "SUBSCRIPTION", null, null },
                    { new Guid("0e1fb667-6cb6-31a9-e8ba-0f67c8dc95fa"), "UPGRADE", "SUBSCRIPTION.UPGRADE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Move a subscription to a higher plan.", true, false, false, true, "SUBSCRIPTION", "Upgrade subscriptions", "SUBSCRIPTION", null, null },
                    { new Guid("15e07f30-717e-0630-b4d1-63fcdb67d1ff"), "CANCEL", "SUBSCRIPTION.CANCEL", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Cancel your subscription now or at the end of its period.", true, false, false, true, "SUBSCRIPTION", "Cancel own subscription", "SUBSCRIPTION", null, null },
                    { new Guid("218fd88d-d136-a771-b6d7-7635e8e328ad"), "MANAGE", "PAYMENT.RECONCILIATION.MANAGE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Resolve reconciliation mismatches.", true, false, true, true, "PAYMENT", "Manage reconciliation", "RECONCILIATION", null, null },
                    { new Guid("33f82a4e-6361-5fa6-fa2e-ef193f080adf"), "OWN", "PAYMENT.INVOICE.VIEW.OWN", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See and download your invoices.", true, false, false, true, "PAYMENT", "View own invoices", "INVOICE", null, null },
                    { new Guid("35f3073c-ad9e-8145-31d6-61fdf20b81ca"), "OWN", "PAYMENT.ORDER.VIEW.OWN", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See your payment orders and receipts.", true, false, false, true, "PAYMENT", "View own payments", "ORDER", null, null },
                    { new Guid("36dec4a6-6f6a-29cf-d63e-e62b02e9beb7"), "CREATE", "PAYMENT.ORDER.CREATE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Start a payment for a plan or service.", true, false, false, true, "PAYMENT", "Create payment orders", "ORDER", null, null },
                    { new Guid("56401859-d122-3e02-0714-9953ab80b991"), "MANAGE", "SUBSCRIPTION.ADMIN.MANAGE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Cancel or change any subscription.", true, false, true, true, "SUBSCRIPTION", "Manage subscriptions", "ADMIN", null, null },
                    { new Guid("68a26078-9e16-99c3-ef1f-5c95444e8056"), "VIEW", "PAYMENT.TRANSACTION.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See every payment order and transaction on the platform.", true, false, true, true, "PAYMENT", "View payment transactions", "TRANSACTION", null, null },
                    { new Guid("6f452090-7b89-424a-4373-0a7a42beca81"), "TENANT", "SUBSCRIPTION.VIEW.TENANT", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See subscriptions of members in your bureau.", true, false, false, true, "SUBSCRIPTION", "View bureau subscriptions", "VIEW", null, null },
                    { new Guid("7405d82b-8ddf-741c-5f2e-331449cf5a41"), "REQUEST", "PAYMENT.REFUND.REQUEST", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Ask for a refund of a captured payment.", true, false, false, true, "PAYMENT", "Request refunds", "REFUND", null, null },
                    { new Guid("87fb3ba8-69b7-dffc-a72d-4f203834135d"), "MANAGE", "SUBSCRIPTION.PLAN.MANAGE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Draft and change plan versions.", true, false, true, true, "SUBSCRIPTION", "Manage plans", "PLAN", null, null },
                    { new Guid("92a32ee3-7084-c3cd-ecfa-5b1e2fe2d82d"), "VIEW", "SUBSCRIPTION.USAGE.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See entitlement usage and remaining limits.", true, false, false, true, "SUBSCRIPTION", "View usage", "USAGE", null, null },
                    { new Guid("934ec3bd-7376-7929-c19f-c231b114be7f"), "DOWNGRADE", "SUBSCRIPTION.DOWNGRADE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Move a subscription to a lower plan.", true, false, false, true, "SUBSCRIPTION", "Downgrade subscriptions", "SUBSCRIPTION", null, null },
                    { new Guid("948ab9e5-af4e-de99-bf37-a2b9e568fffe"), "RESUME", "SUBSCRIPTION.RESUME", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Resume a paused subscription.", true, false, false, true, "SUBSCRIPTION", "Resume subscriptions", "SUBSCRIPTION", null, null },
                    { new Guid("97fbfc34-d1b4-40e0-2e50-d7816e0c2fde"), "REJECT", "PAYMENT.REFUND.REJECT", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Reject refund requests.", true, false, true, true, "PAYMENT", "Reject refunds", "REFUND", null, null },
                    { new Guid("ab46c387-6e34-6b2e-9a46-a5e3fd961aa7"), "VIEW", "PAYMENT.AUDIT.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See financial audit records.", true, false, true, true, "PAYMENT", "View payment audit", "AUDIT", null, null },
                    { new Guid("ac814464-798c-3a6a-82d8-f50ce47124b5"), "OWN", "SUBSCRIPTION.VIEW.OWN", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See your subscriptions, history and entitlements.", true, false, false, true, "SUBSCRIPTION", "View own subscriptions", "VIEW", null, null },
                    { new Guid("b1a8732b-c060-e951-4ef0-a385739b3d7a"), "CONFIGURE", "PAYMENT.GATEWAY.CONFIGURE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Change payment gateway settings.", true, false, true, true, "PAYMENT", "Configure payment gateways", "GATEWAY", null, null },
                    { new Guid("b8fee15b-d99e-e5dc-215b-15b5db68703e"), "PUBLISH", "SUBSCRIPTION.PLAN.PUBLISH", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Publish a plan version and retire the previous one.", true, false, true, true, "SUBSCRIPTION", "Publish plans", "PLAN", null, null },
                    { new Guid("bb04741b-b75c-4ed1-37d3-28efda31b98e"), "VIEW", "SUBSCRIPTION.AUDIT.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See subscription history and audit records.", true, false, false, true, "SUBSCRIPTION", "View subscription audit", "AUDIT", null, null },
                    { new Guid("d31da5ab-8fb1-37f4-6a85-7a36fd858610"), "CREATE", "SUBSCRIPTION.CREATE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Start a subscription to a plan.", true, false, false, true, "SUBSCRIPTION", "Subscribe", "SUBSCRIPTION", null, null },
                    { new Guid("dcc221ce-183d-8b06-838f-a3beea7e31cb"), "MANAGE", "SUBSCRIPTION.PROMOTION.MANAGE", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Create coupons and promotions.", true, false, true, true, "SUBSCRIPTION", "Manage promotions", "PROMOTION", null, null },
                    { new Guid("ea78d806-7628-a067-d054-de7a639eed8d"), "VIEW", "SUBSCRIPTION.CATALOG.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See the published plan catalogue.", true, false, false, true, "SUBSCRIPTION", "View plans", "CATALOG", null, null },
                    { new Guid("f2904681-50e0-fd2d-bd45-2708a89db2ec"), "VIEW", "PAYMENT.RECONCILIATION.VIEW", "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "See gateway settlement reconciliation.", true, false, true, true, "PAYMENT", "View reconciliation", "RECONCILIATION", null, null }
                });

            migrationBuilder.InsertData(
                schema: "identity",
                table: "RolePermissions",
                columns: new[] { "Id", "AssignedByUserId", "AssignedOn", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "IsDeleted", "PermissionId", "RoleId", "UpdatedBy", "UpdatedOn" },
                values: new object[,]
                {
                    { new Guid("0da8133c-d7f0-f929-1531-641d8d033369"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("68a26078-9e16-99c3-ef1f-5c95444e8056"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("0f125c26-277b-4927-12ce-45420113a4fe"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("0e1fb667-6cb6-31a9-e8ba-0f67c8dc95fa"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("13faafd5-1b66-22ff-e8b9-509d24672ba7"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("33f82a4e-6361-5fa6-fa2e-ef193f080adf"), new Guid("48a9a682-24d0-445f-796c-061bda42683c"), null, null },
                    { new Guid("1680d7a7-b7a0-4e78-f77e-e1689cd72b4b"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("079f95c1-81e6-3ecb-2bfd-69e8edc0d15f"), new Guid("32b2e4b8-c2f0-cd58-7514-514c54e75f2f"), null, null },
                    { new Guid("184ab570-c1e2-ed50-943d-1c637c9e4839"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("68a26078-9e16-99c3-ef1f-5c95444e8056"), new Guid("32b2e4b8-c2f0-cd58-7514-514c54e75f2f"), null, null },
                    { new Guid("1f5c3d42-6262-d414-8d14-a4850adf9142"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("33f82a4e-6361-5fa6-fa2e-ef193f080adf"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("23a4f691-d0fe-3f3f-706a-a21a5dcdb4c2"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("35f3073c-ad9e-8145-31d6-61fdf20b81ca"), new Guid("48a9a682-24d0-445f-796c-061bda42683c"), null, null },
                    { new Guid("25439e4e-032d-95fb-77f0-ffb06e8d48b6"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("dcc221ce-183d-8b06-838f-a3beea7e31cb"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("26a8b025-b4e3-9fa8-5047-bda3e267c4ed"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("92a32ee3-7084-c3cd-ecfa-5b1e2fe2d82d"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("2fcb7d38-afb9-aefc-d0fd-53e5e42f857a"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("b8fee15b-d99e-e5dc-215b-15b5db68703e"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("30f7d4df-25cd-8f44-b337-c8c0e0b585a8"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("6f452090-7b89-424a-4373-0a7a42beca81"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("4fc6fd37-3e60-551e-3b24-cb35a24bdd3b"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("f2904681-50e0-fd2d-bd45-2708a89db2ec"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("61755368-24d8-1635-f286-e1fe4f955243"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("bb04741b-b75c-4ed1-37d3-28efda31b98e"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("63c4a53b-aa5a-705d-30ea-e467e90b882a"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("ea78d806-7628-a067-d054-de7a639eed8d"), new Guid("48a9a682-24d0-445f-796c-061bda42683c"), null, null },
                    { new Guid("64d9d891-4d36-a618-c4de-f8e983d01580"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("15e07f30-717e-0630-b4d1-63fcdb67d1ff"), new Guid("48a9a682-24d0-445f-796c-061bda42683c"), null, null },
                    { new Guid("66acdd00-8c99-6831-397f-f57ae2a6d9b3"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("09f85cbb-05cd-09e7-8833-69a2860257bd"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("6efc7150-ee86-dd5a-fffe-71c095663f31"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("15e07f30-717e-0630-b4d1-63fcdb67d1ff"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("709701d0-a2be-bc42-b097-64ef3987c42e"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("56401859-d122-3e02-0714-9953ab80b991"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("71b2014e-e84f-afa6-d3c8-5eb09f6a6cb7"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("ac814464-798c-3a6a-82d8-f50ce47124b5"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("722303af-6e8c-9a5b-2199-10f05eaa6e52"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("7405d82b-8ddf-741c-5f2e-331449cf5a41"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("7ba32ca1-208a-7cef-aec5-302d046f8aa4"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("87fb3ba8-69b7-dffc-a72d-4f203834135d"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("888aef14-b3a8-90e3-1bea-12a95de6f4af"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("35f3073c-ad9e-8145-31d6-61fdf20b81ca"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("8c20ed88-3701-7020-459d-7b82d2e4e38c"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("218fd88d-d136-a771-b6d7-7635e8e328ad"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("97ac705a-e720-7e2a-49d5-2ca18fcbb39b"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("bb04741b-b75c-4ed1-37d3-28efda31b98e"), new Guid("32b2e4b8-c2f0-cd58-7514-514c54e75f2f"), null, null },
                    { new Guid("a0949ca2-c759-dad7-3e48-e79abeadb302"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("b1a8732b-c060-e951-4ef0-a385739b3d7a"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("aefb35a1-855f-5c1a-b656-0b7224badaff"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("934ec3bd-7376-7929-c19f-c231b114be7f"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("b09ddff1-5224-e93b-272f-b75476072f53"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("97fbfc34-d1b4-40e0-2e50-d7816e0c2fde"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("c652defa-07b1-1414-d865-919738ef6de9"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("079f95c1-81e6-3ecb-2bfd-69e8edc0d15f"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("d6069a07-813a-164d-b5a6-b5c6bcdd5cc7"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("36dec4a6-6f6a-29cf-d63e-e62b02e9beb7"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("d759d7d5-5d4a-a300-3b59-7cad8cecb946"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("ab46c387-6e34-6b2e-9a46-a5e3fd961aa7"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("de030c8d-7960-ed4f-f733-c3f10a0cc4b2"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("36dec4a6-6f6a-29cf-d63e-e62b02e9beb7"), new Guid("48a9a682-24d0-445f-796c-061bda42683c"), null, null },
                    { new Guid("de88ffae-dd5c-aa19-2c18-d94f06d8a67d"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("92a32ee3-7084-c3cd-ecfa-5b1e2fe2d82d"), new Guid("48a9a682-24d0-445f-796c-061bda42683c"), null, null },
                    { new Guid("e39b84c7-8495-32d1-b295-df64f34bbe0d"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("ac814464-798c-3a6a-82d8-f50ce47124b5"), new Guid("48a9a682-24d0-445f-796c-061bda42683c"), null, null },
                    { new Guid("e468bb87-21c0-e7be-c713-8bcda3762c59"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("d31da5ab-8fb1-37f4-6a85-7a36fd858610"), new Guid("48a9a682-24d0-445f-796c-061bda42683c"), null, null },
                    { new Guid("e9dddd2d-4b28-9c5e-b036-bf94e539ce5b"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("ea78d806-7628-a067-d054-de7a639eed8d"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("eaf66ab9-de73-18b7-e7a5-11e34eff9034"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("7405d82b-8ddf-741c-5f2e-331449cf5a41"), new Guid("48a9a682-24d0-445f-796c-061bda42683c"), null, null },
                    { new Guid("eb49c9ec-caf4-953e-cb6c-8f4f75d31c2b"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("948ab9e5-af4e-de99-bf37-a2b9e568fffe"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null },
                    { new Guid("ede4771e-dbd5-3104-c14b-b9c41fde687d"), null, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, false, new Guid("d31da5ab-8fb1-37f4-6a85-7a36fd858610"), new Guid("5bbd2d14-d52b-2034-0e19-9c37c399b9ac"), null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("079f95c1-81e6-3ecb-2bfd-69e8edc0d15f"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("09f85cbb-05cd-09e7-8833-69a2860257bd"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("0e1fb667-6cb6-31a9-e8ba-0f67c8dc95fa"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("15e07f30-717e-0630-b4d1-63fcdb67d1ff"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("218fd88d-d136-a771-b6d7-7635e8e328ad"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("33f82a4e-6361-5fa6-fa2e-ef193f080adf"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("35f3073c-ad9e-8145-31d6-61fdf20b81ca"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("36dec4a6-6f6a-29cf-d63e-e62b02e9beb7"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("56401859-d122-3e02-0714-9953ab80b991"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("68a26078-9e16-99c3-ef1f-5c95444e8056"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("6f452090-7b89-424a-4373-0a7a42beca81"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("7405d82b-8ddf-741c-5f2e-331449cf5a41"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("87fb3ba8-69b7-dffc-a72d-4f203834135d"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("92a32ee3-7084-c3cd-ecfa-5b1e2fe2d82d"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("934ec3bd-7376-7929-c19f-c231b114be7f"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("948ab9e5-af4e-de99-bf37-a2b9e568fffe"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("97fbfc34-d1b4-40e0-2e50-d7816e0c2fde"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("ab46c387-6e34-6b2e-9a46-a5e3fd961aa7"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("ac814464-798c-3a6a-82d8-f50ce47124b5"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("b1a8732b-c060-e951-4ef0-a385739b3d7a"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("b8fee15b-d99e-e5dc-215b-15b5db68703e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("bb04741b-b75c-4ed1-37d3-28efda31b98e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("d31da5ab-8fb1-37f4-6a85-7a36fd858610"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("dcc221ce-183d-8b06-838f-a3beea7e31cb"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("ea78d806-7628-a067-d054-de7a639eed8d"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("f2904681-50e0-fd2d-bd45-2708a89db2ec"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("0da8133c-d7f0-f929-1531-641d8d033369"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("0f125c26-277b-4927-12ce-45420113a4fe"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("13faafd5-1b66-22ff-e8b9-509d24672ba7"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("1680d7a7-b7a0-4e78-f77e-e1689cd72b4b"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("184ab570-c1e2-ed50-943d-1c637c9e4839"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("1f5c3d42-6262-d414-8d14-a4850adf9142"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("23a4f691-d0fe-3f3f-706a-a21a5dcdb4c2"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("25439e4e-032d-95fb-77f0-ffb06e8d48b6"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("26a8b025-b4e3-9fa8-5047-bda3e267c4ed"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("2fcb7d38-afb9-aefc-d0fd-53e5e42f857a"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("30f7d4df-25cd-8f44-b337-c8c0e0b585a8"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("4fc6fd37-3e60-551e-3b24-cb35a24bdd3b"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("61755368-24d8-1635-f286-e1fe4f955243"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("63c4a53b-aa5a-705d-30ea-e467e90b882a"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("64d9d891-4d36-a618-c4de-f8e983d01580"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("66acdd00-8c99-6831-397f-f57ae2a6d9b3"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("6efc7150-ee86-dd5a-fffe-71c095663f31"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("709701d0-a2be-bc42-b097-64ef3987c42e"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("71b2014e-e84f-afa6-d3c8-5eb09f6a6cb7"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("722303af-6e8c-9a5b-2199-10f05eaa6e52"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("7ba32ca1-208a-7cef-aec5-302d046f8aa4"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("888aef14-b3a8-90e3-1bea-12a95de6f4af"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("8c20ed88-3701-7020-459d-7b82d2e4e38c"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("97ac705a-e720-7e2a-49d5-2ca18fcbb39b"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("a0949ca2-c759-dad7-3e48-e79abeadb302"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("aefb35a1-855f-5c1a-b656-0b7224badaff"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b09ddff1-5224-e93b-272f-b75476072f53"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("c652defa-07b1-1414-d865-919738ef6de9"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("d6069a07-813a-164d-b5a6-b5c6bcdd5cc7"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("d759d7d5-5d4a-a300-3b59-7cad8cecb946"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("de030c8d-7960-ed4f-f733-c3f10a0cc4b2"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("de88ffae-dd5c-aa19-2c18-d94f06d8a67d"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("e39b84c7-8495-32d1-b295-df64f34bbe0d"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("e468bb87-21c0-e7be-c713-8bcda3762c59"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("e9dddd2d-4b28-9c5e-b036-bf94e539ce5b"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("eaf66ab9-de73-18b7-e7a5-11e34eff9034"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("eb49c9ec-caf4-953e-cb6c-8f4f75d31c2b"));

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("ede4771e-dbd5-3104-c14b-b9c41fde687d"));
        }
    }
}

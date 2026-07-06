using ModelContextProtocol.Server;
using Npgsql;
using System.ComponentModel;
using System.Text.Json;

[McpServerToolType]
public static class CartTools
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    [McpServerTool, Description("Lists all registered users of the ProteinBlog site with their id, username, email and signup date. Read-only.")]
    public static async Task<string> ListUsers(NpgsqlDataSource db)
    {
        await using var cmd = db.CreateCommand(
            """
            SELECT "Id", "Username", "Email", "CreatedAt"
            FROM "Users"
            ORDER BY "Id"
            """);

        await using var reader = await cmd.ExecuteReaderAsync();
        var users = new List<object>();
        while (await reader.ReadAsync())
        {
            users.Add(new
            {
                Id = reader.GetInt32(0),
                Username = reader.GetString(1),
                Email = reader.GetString(2),
                CreatedAt = reader.GetDateTime(3),
            });
        }

        return JsonSerializer.Serialize(users, JsonOptions);
    }

    [McpServerTool, Description("Gets the shopping cart of a ProteinBlog user by username. Returns product slug, quantity and last-updated time for each cart item. Read-only.")]
    public static async Task<string> GetUserCart(
        NpgsqlDataSource db,
        [Description("The username whose cart to fetch")] string username)
    {
        await using var cmd = db.CreateCommand(
            """
            SELECT c."ProductSlug", c."Quantity", c."UpdatedAt"
            FROM "CartItems" c
            JOIN "Users" u ON u."Id" = c."UserId"
            WHERE u."Username" = @username
            ORDER BY c."UpdatedAt" DESC
            """);
        cmd.Parameters.AddWithValue("username", username);

        await using var reader = await cmd.ExecuteReaderAsync();
        var items = new List<object>();
        while (await reader.ReadAsync())
        {
            items.Add(new
            {
                ProductSlug = reader.GetString(0),
                Quantity = reader.GetInt32(1),
                UpdatedAt = reader.GetDateTime(2),
            });
        }

        if (items.Count == 0)
        {
            return $"No cart items found for user '{username}' (the user may not exist or their cart is empty).";
        }

        return JsonSerializer.Serialize(items, JsonOptions);
    }
}

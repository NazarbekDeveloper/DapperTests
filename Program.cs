using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;


string connectionString =
    "Server=BEKZALATOY\\MSSQLSERVER01;" +
    "Database=NorthWindDb;" +
    "Integrated Security=True;" +
    "TrustServerCertificate=True;";

IDbConnection ulanish = new SqlConnection(connectionString);

// QueryAsync<> metodi: Select 

//string sqlQuery =
//                """
//                select ProductName from products;
//                """;
//IEnumerable<string> productNames = await ulanish.QueryAsync<string>(sqlQuery);
//foreach (string productName in productNames)
//{
//    Console.WriteLine(productName);
//}


// ExecuteScalarAsync<> metodi: Faqat bitta qiymat qaytaruvchi metod. Odatda Count, Sum, Min, Max kabi funksiyalar bilan ishlatiladi.

//string sqlQuery1 =
//    """
//    select * from Products;
//    """;
//int firstProductId = await ulanish.ExecuteScalarAsync<int>(sqlQuery1);
//Console.WriteLine(firstProductId);

// ExecuteScalarAsync

//string sqlQuery2 =
//    """
//    select ProductName from Products
//    where ProductID = 12;
//    """;
//string? count = await ulanish.ExecuteScalarAsync<string>(sqlQuery2);
//Console.WriteLine(count);

//QueryFirstOrDefaultAsync<> metodi: Agar natija to'plami bo'sh bo'lsa, u default qiymatni qaytaradi. Agar natija to'plamida bir nechta satr bo'lsa, u birinchi satrni qaytaradi.

string sqlQuery3 =
    """
    select top 1 ProductName from Products;
    """;
var firstProductName = await ulanish.QuerySingleOrDefaultAsync<string>(sqlQuery3);
Console.WriteLine(firstProductName);







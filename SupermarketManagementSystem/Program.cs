
using SupermarketManagementSystem.Controllers;
using SupermarketManagementSystem.Models;
using SupermarketManagementSystem.Services;

// ======================================
// INITIALIZATION
// ======================================

FileManager fileManager = new FileManager();
Store store = new Store();
SalesReportService salesReportService = new SalesReportService();

List<Product> savedProducts;
List<Customer> customers;
List<Transaction> savedTransactions;

// ======================================
// LOAD SAVED DATA
// ======================================

try
{
    savedProducts = fileManager.LoadProducts();
    customers = fileManager.LoadCustomers();
    savedTransactions = fileManager.LoadTransactions();

    Console.WriteLine("Saved data loaded successfully.");
}
catch (Exception ex)
{
    Console.WriteLine($"Unable to load saved data: {ex.Message}");
    return;
}

// ======================================
// LOAD PRODUCTS
// ======================================

if (savedProducts.Count > 0)
{
    foreach (Product product in savedProducts)
        store.AddProduct(product);

    Console.WriteLine("Products loaded successfully.");
}
else
{
    Product product1 = new Product("Pen", 10, 5);
    Product product2 = new Product("Paper", 5, 50);

    store.AddProduct(product1);
    store.AddProduct(product2);

    try
    {
        fileManager.SaveProducts(store.Products.ToList());
        Console.WriteLine("Initial products saved successfully.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Unable to save initial products: {ex.Message}");
        return;
    }
}

// ======================================
// LOAD BILLING SERVICE
// ======================================

BillingService billingService = new BillingService(savedTransactions);

ShoppingCart? cart = null;

// ======================================
// MAIN MENU
// ======================================

bool running = true;

while (running)
{
    Console.WriteLine("\n========== CITY MART ==========");
    Console.WriteLine("1. Product Management");
    Console.WriteLine("2. Customer Management");
    Console.WriteLine("3. Shopping Cart");
    Console.WriteLine("4. Transaction History");
    Console.WriteLine("5. Sales Reports");
    Console.WriteLine("6. Exit");

    Console.Write("\nEnter choice: ");
    string? choice = Console.ReadLine();

    try
    {
        switch (choice)
        {
            // ======================================
            // PRODUCT MANAGEMENT
            // ======================================

            case "1":

                bool productMenu = true;

                while (productMenu)
                {
                    Console.WriteLine("\n===== PRODUCT MANAGEMENT =====");
                    Console.WriteLine("1. Add Product");
                    Console.WriteLine("2. View All Products");
                    Console.WriteLine("3. View Available Products");
                    Console.WriteLine("4. Search Product By ID");
                    Console.WriteLine("5. Search Product By Name");
                    Console.WriteLine("6. Update Product Price");
                    Console.WriteLine("7. Update Product Stock");
                    Console.WriteLine("8. Low Stock Products");
                    Console.WriteLine("9. Back");

                    Console.Write("\nEnter choice: ");
                    string? productChoice = Console.ReadLine();

                    try
                    {
                        switch (productChoice)
                        {
                            case "1":

                                Console.Write("Product name: ");
                                string? name = Console.ReadLine();

                                Console.Write("Price: ");
                                decimal price =
                                    decimal.Parse(Console.ReadLine()!);

                                Console.Write("Quantity: ");
                                int quantity =
                                    int.Parse(Console.ReadLine()!);

                                Product newProduct =
                                    new Product(name!, price, quantity);

                                store.AddProduct(newProduct);

                                fileManager.SaveProducts(
                                    store.Products.ToList());

                                Console.WriteLine("Product added successfully.");

                                break;

                            case "2":

                                store.GetAllProducts();
                                break;

                            case "3":

                                store.GetAvailableProducts();
                                break;

                            case "4":

                                Console.Write("Product ID: ");

                                int searchId =
                                    int.Parse(Console.ReadLine()!);

                                Product searchedProduct =
                                    store.GetProductById(searchId);

                                Console.WriteLine(searchedProduct);
                                break;

                            case "5":

                                Console.Write("Product name: ");

                                List<Product> products =
                                    store.GetProductByName(
                                        Console.ReadLine()!);

                                if (products.Count == 0)
                                {
                                    Console.WriteLine("No products found.");
                                }
                                else
                                {
                                    foreach (Product product in products)
                                        Console.WriteLine(product);
                                }

                                break;

                            case "6":

                                Console.Write("Product ID: ");

                                int priceId =
                                    int.Parse(Console.ReadLine()!);

                                Console.Write("New price: ");

                                decimal newPrice =
                                    decimal.Parse(Console.ReadLine()!);

                                store.UpdateProductPrice(
                                    priceId, newPrice);

                                fileManager.SaveProducts(
                                    store.Products.ToList());

                                Console.WriteLine("Product price updated.");

                                break;

                            case "7":

                                Console.Write("Product ID: ");

                                int stockId =
                                    int.Parse(Console.ReadLine()!);

                                Console.Write("New quantity: ");

                                int newStock =
                                    int.Parse(Console.ReadLine()!);

                                store.UpdateProductStockQuantity(
                                    stockId, newStock);

                                fileManager.SaveProducts(
                                    store.Products.ToList());

                                Console.WriteLine("Product stock updated.");

                                break;

                            case "8":

                                store.DisplayLowStockProducts();
                                break;

                            case "9":

                                productMenu = false;
                                break;

                            default:

                                Console.WriteLine("Invalid choice.");
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                }

                break;

            // ======================================
            // CUSTOMER MANAGEMENT
            // ======================================

            case "2":

                bool customerMenu = true;

                while (customerMenu)
                {
                    Console.WriteLine("\n===== CUSTOMER MANAGEMENT =====");
                    Console.WriteLine("1. Register Customer");
                    Console.WriteLine("2. View Customers");
                    Console.WriteLine("3. Back");

                    Console.Write("\nEnter choice: ");
                    string? customerChoice = Console.ReadLine();

                    try
                    {
                        switch (customerChoice)
                        {
                            case "1":

                                Console.Write("Customer name: ");
                                string? customerName = Console.ReadLine();

                                Console.Write("Phone number: ");
                                string? phone = Console.ReadLine();

                                Customer customer =
                                    new Customer(customerName!, phone!);

                                customers.Add(customer);

                                fileManager.SaveCustomers(customers);

                                Console.WriteLine(
                                    $"Customer registered. ID: {customer.Id}");

                                break;

                            case "2":

                                if (customers.Count == 0)
                                {
                                    Console.WriteLine(
                                        "No customers registered.");
                                }
                                else
                                {
                                    foreach (Customer c in customers)
                                        Console.WriteLine(c);
                                }

                                break;

                            case "3":

                                customerMenu = false;
                                break;

                            default:

                                Console.WriteLine("Invalid choice.");
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                }

                break;

            // ======================================
            // SHOPPING CART
            // ======================================

            case "3":

                // Select customer if cart does not exist

                if (cart == null)
                {
                    if (customers.Count == 0)
                    {
                        Console.WriteLine(
                            "Please register a customer first.");

                        break;
                    }

                    Console.WriteLine("\n===== SELECT CUSTOMER =====");

                    foreach (Customer c in customers)
                        Console.WriteLine(c);

                    Console.Write("\nEnter customer ID: ");

                    int customerId =
                        int.Parse(Console.ReadLine()!);

                    Customer? selectedCustomer =
                        customers.FirstOrDefault(
                            c => c.Id == customerId);

                    if (selectedCustomer == null)
                    {
                        Console.WriteLine("Customer not found.");
                        break;
                    }

                    cart = new ShoppingCart(selectedCustomer);
                }

                bool cartMenu = true;

                while (cartMenu)
                {
                    Console.WriteLine(
                        $"\n===== SHOPPING CART: {cart.Customer.Name} =====");

                    Console.WriteLine("1. View Products");
                    Console.WriteLine("2. Add Product");
                    Console.WriteLine("3. Remove Product");
                    Console.WriteLine("4. View Cart");
                    Console.WriteLine("5. View Subtotal");
                    Console.WriteLine("6. Checkout");
                    Console.WriteLine("7. Back");

                    Console.Write("\nEnter choice: ");

                    string? cartChoice = Console.ReadLine();

                    try
                    {
                        switch (cartChoice)
                        {
                            case "1":

                                store.GetAvailableProducts();
                                break;

                            case "2":

                                Console.Write("Product ID: ");

                                int productId =
                                    int.Parse(Console.ReadLine()!);

                                Product selectedProduct =
                                    store.GetProductById(productId);

                                Console.Write("Quantity: ");

                                int buyQuantity =
                                    int.Parse(Console.ReadLine()!);

                                CartItem item =
                                    new CartItem(
                                        selectedProduct, buyQuantity);

                                cart.AddItemToCart(item);

                                Console.WriteLine(
                                    "Product added to cart.");

                                break;

                            case "3":

                                Console.Write("Product ID to remove: ");

                                int removeId =
                                    int.Parse(Console.ReadLine()!);

                                cart.RemoveItemFromCart(removeId);

                                Console.WriteLine("Product removed.");
                                break;

                            case "4":

                                cart.GetAllCartItems();
                                break;

                            case "5":

                                Console.WriteLine(
                                    $"Subtotal: Rs. {cart.GetSubtotal()}");

                                break;

                            // ======================================
                            // BILLING AND CHECKOUT
                            // ======================================

                            case "6":

                                string receipt =
                                    billingService.Checkout(cart);

                                // Save updated product stock
                                fileManager.SaveProducts(
                                    store.Products.ToList());

                                // Save complete transaction history
                                fileManager.SaveTransactions(
                                    billingService.Transactions.ToList());

                                // Get latest transaction ID
                                int transactionId =
                                    billingService.Transactions.Last().Id;

                                // Save receipt
                                fileManager.SaveReceipt(
                                    receipt, transactionId);

                                // Display receipt
                                Console.WriteLine("\n" + receipt);

                                // Clear cart after successful saving
                                cart.ClearCart();

                                // Reset cart for next customer
                                cart = null;

                                Console.WriteLine(
                                    "Checkout completed successfully!");

                                cartMenu = false;

                                break;

                            case "7":

                                cartMenu = false;
                                break;

                            default:

                                Console.WriteLine("Invalid choice.");
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                }

                break;

            // ======================================
            // TRANSACTION HISTORY
            // ======================================

            case "4":

                billingService.GetTransactionHistory();
                break;

            // ======================================
            // SALES REPORTS
            // ======================================

            case "5":

                bool reportMenu = true;

                while (reportMenu)
                {
                    Console.WriteLine("\n========== SALES REPORTS ==========");
                    Console.WriteLine("1. Products Ordered By Price");
                    Console.WriteLine("2. Low Stock Products");
                    Console.WriteLine("3. Most Expensive Product");
                    Console.WriteLine("4. Total Available Products");
                    Console.WriteLine("5. Total Sales");
                    Console.WriteLine("6. Top 3 Best Sellers");
                    Console.WriteLine("7. Transactions By Customer Name");
                    Console.WriteLine("8. Back");

                    Console.Write("\nEnter choice: ");
                    string? reportChoice = Console.ReadLine();

                    try
                    {
                        switch (reportChoice)
                        {
                            case "1":

                                Console.WriteLine(
                                    "\nProducts Ordered By Price:");

                                foreach (Product product in
                                         store.GetProductsOrderByPrice())
                                {
                                    Console.WriteLine(product);
                                }

                                break;

                            case "2":

                                store.DisplayLowStockProducts();
                                break;

                            case "3":

                                store.GetMostExpensiveProduct();
                                break;

                            case "4":

                                store.GetTotalAvailableProducts();
                                break;

                            case "5":

                                decimal totalSales =
                                    salesReportService.GetTotalSales(
                                        billingService.Transactions);

                                Console.WriteLine(
                                    $"Total Sales: Rs. {totalSales}");

                                break;

                            case "6":

                                salesReportService.GetTopThreeBestSellers(
                                    billingService.Transactions);

                                break;

                            case "7":

                                Console.Write("Enter customer name: ");
                                string? customerName = Console.ReadLine();

                                salesReportService.GetTransactionsByCustomerName(
                                    billingService.Transactions,
                                    customerName!);

                                break;

                            case "8":

                                reportMenu = false;
                                break;

                            default:

                                Console.WriteLine("Invalid choice.");
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                }

                break;

            // ======================================
            // EXIT
            // ======================================

            case "6":

                running = false;

                Console.WriteLine(
                    "Thank you for visiting City Mart!");

                break;

            default:

                Console.WriteLine("Invalid choice.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

# Simple Store Simulator

An F# project that simulates a simple store and shopping cart.

## Team Modules

| Member | Responsibility | Main File(s) |
|---|---|---|
| Member 1 | Product Catalog & Data Model | `Product.fs` |
| Member 2 | Browse Products & GUI | `ProductForm.fs` |
| Member 3 | Add to Cart | `CartOperations.fs` |
| Member 4 | View Cart | `CartForm.fs` |
| Member 5 | Remove from Cart | `CartRemoval.fs` |
| Member 6 | Checkout & Total Calculation | `Checkout.fs`, `CheckoutForm.fs` |
| Member 7 | Main Application, Integration & Testing | `MainForm.fs`, `Program.fs` |

## Technologies

- F#
- .NET
- Windows Forms

  
Mirna member3 cart operations
### CartOperations.fs
- **Cart Management:** Stores cart items as a list of product names and provides functions to retrieve, update, and clear the cart.
- **Cart Changed Event:** Defines an event that is triggered whenever the cart is updated or cleared.
- **Product Validation:** Validates product names against the existing product catalog and handles empty or invalid product names.
- **Quantity Counting:** Calculates how many times a specific product appears in the cart.
- **Cart Quantities:** Groups repeated products and calculates the quantity of each product, sorting the results alphabetically.
- **Add to Cart:** Adds a validated product to a given cart list and returns either the updated list or an error message.
- **Add to Current Cart:** Adds a product to the current cart, updates the cart state, triggers the cart-changed event, and returns the product name and its updated quantity.

Ganna member4 view cart
### CartForm.fs
- **Cart Display Rows:** Converts the cart (a list of product names) into display rows. Repeated products are grouped using `cartQuantities`, each name is looked up in the product catalog, and the subtotal (price × quantity) is calculated. Names not found in the catalog are ignored.
- **Shopping Cart Form:** Builds the Windows Forms cart window with a header, a product grid, a summary card, and a footer, using the same color theme as the product catalog form.
- **Cart Grid:** Displays each product in the cart with its name, unit price, quantity, and subtotal.
- **Empty Cart Message:** Hides the grid and shows a friendly message when the cart has no items.
- **Cart Summary:** Shows the total number of items, the number of different products, and the cart total.
- **Refresh Function:** Redraws the grid, summary labels, and status text from the current cart contents.
- **Auto-Update:** Subscribes to the `cartChanged` event from `CartOperations.fs`, so the form updates automatically whenever an item is added, removed, or the cart is cleared. The subscription is disposed when the form closes.
- **Show Cart Form:** Provides `createCartForm` to build the form and `showCartForm` to open it, so the Main Menu can call it.

---

## Study Guide

### What the app does

- Shows a catalog of four products.
- Adds products to the cart by name and rejects blank or unknown names.
- Removes one or all copies of a product.
- Shows cart quantities, subtotals, and the total.
- Builds an order summary and clears the cart after a successful purchase.
- Updates the main-menu and cart summaries when the cart changes.

### Project map

| File | Purpose |
|---|---|
| [src/Product.fs](src/Product.fs) | Defines the `Product` record and in-memory catalog; provides product search and lookup functions. |
| [src/CartOperations.fs](src/CartOperations.fs) | Owns the current cart, adds validated products, and publishes the `cartChanged` event. |
| [src/CartRemoval.fs](src/CartRemoval.fs) | Defines removal outcomes and functions for removing one or all matching items. |
| [src/ProductForm.fs](src/ProductForm.fs) | Builds the product-catalog window and reports the selected product to the main menu. |
| [src/CartForm.fs](src/CartForm.fs) | Builds the cart window, grouping repeated products and displaying quantities and totals. |
| [src/Checkout.fs](src/Checkout.fs) | Creates order lines and summaries, calculates totals, validates checkout, and clears the cart on success. |
| [src/CheckoutForm.fs](src/CheckoutForm.fs) | Builds the checkout window and handles confirmation or cancellation. |
| [MainForm.fs](MainForm.fs) | Builds the main menu and connects the catalog, cart, removal, and checkout features. |
| [Program.fs](Program.fs) | Windows Forms application entry point; starts the main menu. |
| [Tests.fs](Tests.fs) | xUnit tests for product lookup, cart operations/removal, and checkout. |
| [Simple-Store-Simulator.fsproj](Simple-Store-Simulator.fsproj) | App project settings and ordered list of F# source files to compile. |
| [Simple-Store-Simulator.Tests/Simple-Store-Simulator.Tests.fsproj](Simple-Store-Simulator.Tests/Simple-Store-Simulator.Tests.fsproj) | xUnit test project; links the root `Tests.fs` and references the app project. |

### Source compile order

F# source files are compiled in the order listed in the app `.fsproj`. A file can only use modules compiled before it. For example, `CartOperations.fs` uses `Product`, and `Program.fs` calls `MainForm`, so those dependencies must appear earlier in the compile list.

### How the main flows work

#### Adding an item

1. The user enters or selects a product name in the main menu.
2. `MainForm.fs` calls `CartOperations.addToCurrentCart`.
3. `CartOperations.fs` looks up the product. If found, it adds the catalog's canonical product name to the cart.
4. Updating the cart publishes `cartChanged`; open windows use this event to refresh their summaries.

The cart is represented as a `string list` of product names. Repeated names represent quantity. For example, `["Mouse"; "Mouse"]` means two mice.

#### Removing an item

`CartRemoval.removeFromCart` removes the first matching item, while `removeAllOf` removes every matching item. Both return a `RemovalResult` such as `Removed`, `NotInCart`, `InvalidName`, or `EmptyCart`. The main menu displays the appropriate status and updates the shared cart when removal succeeds.

#### Checking out

`Checkout.buildOrderLines` groups cart names, finds their catalog products, and calculates each subtotal. `buildOrderSummary` validates the cart and calculates the final total. When checkout succeeds, `Checkout.checkout` clears the cart, which triggers the `cartChanged` event. Monetary values use F# `decimal`.

### Build, test, and run

Run these commands from the repository root in PowerShell:

```powershell
# Build the Windows desktop app
dotnet build .\Simple-Store-Simulator.fsproj

# Run the xUnit tests
dotnet test .\Simple-Store-Simulator.Tests\Simple-Store-Simulator.Tests.fsproj

# Launch the Windows Forms app
dotnet run --project .\Simple-Store-Simulator.fsproj
```

The app uses Windows Forms and targets `net10.0-windows`, so it must run on Windows. The test project links the root `Tests.fs`; edit that file to add or change these tests.

### Useful F# concepts in this project

- **Modules:** `module Product`, `module CartOperations`, and similar declarations group related functions and types.
- **Records:** `Product`, `OrderLine`, and `OrderSummary` group named values together.
- **Lists:** Product data and cart contents use F# lists, such as `Product list` and `string list`.
- **Options:** `Product.searchProduct` returns `Some product` when found or `None` when it is not.
- **Results:** Operations that can fail use `Result`, with `Ok value` for success and `Error message` for failure.
- **Discriminated unions:** `CartRemoval.RemovalResult` describes the possible outcomes of a removal operation.
- **Events:** `cartChanged` notifies open UI forms when shared cart state changes.
- **Pipelines and higher-order functions:** Functions such as `List.map`, `List.choose`, `List.sumBy`, and `List.countBy` transform and summarize data.
- **Mutable state:** The current cart is mutable shared state inside `CartOperations`; most other calculations return new values instead of changing their input.

### Suggested study order

1. Start with [src/Product.fs](src/Product.fs) to understand the product record and catalog.
2. Read [src/CartOperations.fs](src/CartOperations.fs) for validation, `Result`, list operations, mutable state, and events.
3. Read [src/CartRemoval.fs](src/CartRemoval.fs) for the `RemovalResult` union and cart transformations.
4. Read [src/Checkout.fs](src/Checkout.fs) for grouping, subtotals, validation, and order summaries.
5. Look at [MainForm.fs](MainForm.fs) to see how the business logic is connected to user actions.
6. Read the individual form files to see how Windows Forms controls display and react to that logic.
7. Use [Tests.fs](Tests.fs) to see examples of the expected behavior.

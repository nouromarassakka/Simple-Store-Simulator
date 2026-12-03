module Checkout

open Product
open CartOperations

// One line of the order: a product, how many were bought, and price x quantity
type OrderLine =
    { Item: Product
      Quantity: int
      Subtotal: decimal }

// The full order shown on the checkout form and in the confirmation message
type OrderSummary =
    { Lines: OrderLine list
      TotalItems: int
      Total: decimal }

// Turns the cart (a list of product names) into order lines.
// Repeated names are grouped by cartQuantities; names not in the catalog are ignored.
let buildOrderLines (items: string list) : OrderLine list =
    cartQuantities items
    |> List.choose (fun (name, qty) ->
        match searchProduct name with
        | Some p -> Some { Item = p; Quantity = qty; Subtotal = p.Price * decimal qty }
        | None -> None)

// Total price of everything in the cart
let calculateTotal (items: string list) : decimal =
    buildOrderLines items |> List.sumBy (fun l -> l.Subtotal)

// The cart must contain at least one valid product to be checked out
let validateCart (items: string list) : Result<string list, string> =
    if List.isEmpty (buildOrderLines items) then
        Error "Your cart is empty. Please add at least one product before checking out."
    else
        Ok items

// Builds the order summary, or returns an error if the cart is empty
let buildOrderSummary (items: string list) : Result<OrderSummary, string> =
    match validateCart items with
    | Error msg -> Error msg
    | Ok valid ->
        let lines = buildOrderLines valid
        Ok { Lines = lines
             TotalItems = lines |> List.sumBy (fun l -> l.Quantity)
             Total = lines |> List.sumBy (fun l -> l.Subtotal) }

// Text displayed after a successful purchase
let confirmationMessage (summary: OrderSummary) : string =
    sprintf
        "Thank you for your purchase!\n\nItems purchased: %d\nTotal paid: %s\n\nYour order has been confirmed."
        summary.TotalItems
        (summary.Total.ToString("N2"))

// Performs the checkout on the current cart:
// validates it, builds the summary, then clears the cart (which fires cartChanged,
// so the cart form updates automatically).
let checkout () : Result<OrderSummary, string> =
    match buildOrderSummary (getCart ()) with
    | Error msg -> Error msg
    | Ok summary ->
        clearCart ()
        Ok summary

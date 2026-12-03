module Tests

open Xunit
open Product
open CartOperations
open Checkout

// Several tests use the one global cart, so run them one at a time
[<assembly: CollectionBehavior(DisableTestParallelization = true)>]
do ()

let private reset () = clearCart ()

// ---------------- Member 1: Product ----------------
[<Fact>]
let ``catalog has 4 products`` () =
    Assert.Equal(4, getProductsCount ())

[<Fact>]
let ``search ignores case`` () =
    Assert.Equal(Some 25000M, getProductPrice "laptop")

[<Fact>]
let ``search trims spaces`` () =
    Assert.True(productExists "  Mouse ")

[<Fact>]
let ``unknown or blank product is None`` () =
    Assert.Equal(None, searchProduct "Phone")
    Assert.Equal(None, searchProduct "   ")

// ---------------- Member 3: CartOperations ----------------
[<Fact>]
let ``addToCart uses the catalog spelling`` () =
    Assert.Equal<Result<string list, string>>(Ok [ "Mouse" ], addToCart [] "mouse")

[<Fact>]
let ``addToCart rejects unknown product`` () =
    Assert.Equal<Result<string list, string>>(
        Error "Product 'Phone' does not exist in the store.",
        addToCart [] "Phone")

[<Fact>]
let ``addToCart rejects blank name`` () =
    Assert.Equal<Result<string list, string>>(
        Error "Please select or enter a product name.",
        addToCart [] "  ")

[<Fact>]
let ``cartQuantities groups and sorts`` () =
    Assert.Equal<(string * int) list>(
        [ ("Laptop", 1); ("Mouse", 2) ],
        cartQuantities [ "Mouse"; "Laptop"; "Mouse" ])

[<Fact>]
let ``addToCurrentCart counts quantity and fires cartChanged`` () =
    reset ()
    let fired = ref 0
    use _sub = cartChanged |> Observable.subscribe (fun () -> fired.Value <- fired.Value + 1)
    Assert.Equal<Result<string * int, string>>(Ok ("Mouse", 1), addToCurrentCart "Mouse")
    Assert.Equal<Result<string * int, string>>(Ok ("Mouse", 2), addToCurrentCart "mouse")
    Assert.Equal<string list>([ "Mouse"; "Mouse" ], getCart ())
    Assert.Equal(2, fired.Value)
    reset ()

[<Fact>]
let ``failed add leaves the cart unchanged`` () =
    reset ()
    addToCurrentCart "Mouse" |> ignore
    Assert.True(Result.isError (addToCurrentCart "Phone"))
    Assert.Equal<string list>([ "Mouse" ], getCart ())
    reset ()

// ---------------- Member 5: CartRemoval ----------------
[<Fact>]
let ``remove one removes only the first match`` () =
    Assert.Equal(
        CartRemoval.Removed [ "Laptop"; "Mouse" ],
        CartRemoval.removeFromCart "mouse" [ "Mouse"; "Laptop"; "Mouse" ])

[<Fact>]
let ``remove all removes every match`` () =
    Assert.Equal(
        CartRemoval.Removed [ "Laptop" ],
        CartRemoval.removeAllOf "Mouse" [ "Mouse"; "Laptop"; "Mouse" ])

[<Fact>]
let ``removal edge cases`` () =
    Assert.Equal(CartRemoval.NotInCart "Phone", CartRemoval.removeFromCart "Phone" [ "Mouse" ])
    Assert.Equal(CartRemoval.EmptyCart, CartRemoval.removeFromCart "Mouse" [])
    Assert.Equal(CartRemoval.InvalidName, CartRemoval.removeFromCart "  " [ "Mouse" ])
    Assert.Equal(CartRemoval.InvalidName, CartRemoval.removeFromCart "" [])

// ---------------- Member 6: Checkout ----------------
[<Fact>]
let ``total of 2 Mouse + 1 Laptop is 25700`` () =
    Assert.Equal(25700M, calculateTotal [ "Mouse"; "Mouse"; "Laptop" ])

[<Fact>]
let ``empty cart total is 0 and unknown names are ignored`` () =
    Assert.Equal(0M, calculateTotal [])
    Assert.Equal(350M, calculateTotal [ "Phone"; "Mouse" ])

[<Fact>]
let ``validateCart rejects an empty cart`` () =
    Assert.Equal<Result<string list, string>>(
        Error "Your cart is empty. Please add at least one product before checking out.",
        validateCart [])

[<Fact>]
let ``order summary for Mouse x2 + Keyboard`` () =
    match buildOrderSummary [ "Mouse"; "Mouse"; "Keyboard" ] with
    | Ok s ->
        Assert.Equal(3, s.TotalItems)
        Assert.Equal(1450M, s.Total)        // 350*2 + 750
        Assert.Equal(2, List.length s.Lines)
    | Error msg -> failwith msg

[<Fact>]
let ``checkout returns the summary and clears the cart`` () =
    reset ()
    setCart [ "Laptop"; "Headphones" ]
    match checkout () with
    | Ok s ->
        Assert.Equal(26200M, s.Total)       // 25000 + 1200
        Assert.Equal<string list>([], getCart ())
    | Error msg -> failwith msg

[<Fact>]
let ``checkout on an empty cart is an error`` () =
    reset ()
    Assert.True(Result.isError (checkout ()))

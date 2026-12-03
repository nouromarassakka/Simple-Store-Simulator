module CartRemoval
open System 

// RESULT TYPE
// describing every possible outcome of a removal attempt
type RemovalResult =
    // the item was found and removed
    | Removed of newCart: string list
    // the item name is valid but not in the cart
    | NotInCart of productName: string
    // the user gave an empty message
    | InvalidName
    // the cart has no items at all
    | EmptyCart


// HELPER FUNCTIONS
let private sameName(a: string) (b: string) : bool =
    String.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase)

let cartContains (name: string) (cart: string list): bool =
    List.exists(fun item -> sameName item name) cart

let countInCart(name: string) (cart: string list): int =
    cart |> List.filter(fun item -> sameName item name) |> List.length

let private removeFirstOccurrence (name: string) (cart: string list) :string list =
    let rec loop items =
        match items with
        |[]-> []
        |head :: tail when sameName head name -> tail
        |head :: tail-> head:: loop tail
    loop cart


// MAIN FUNCTIONS
let removeFromCart(name: string) (cart: string list): RemovalResult=
    if String.IsNullOrWhiteSpace name then
        InvalidName
    elif List.isEmpty cart then
        EmptyCart
    elif not(cartContains name cart) then
        NotInCart(name.Trim())
    else
        Removed(removeFirstOccurrence name cart)

let removeAllOf (name: string) (cart: string list): RemovalResult =
    if String.IsNullOrWhiteSpace name then
        InvalidName
    elif List.isEmpty cart then
        EmptyCart
    elif not(cartContains name cart) then
        NotInCart(name.Trim())

    else
        Removed(cart |> List.filter(fun item-> not(sameName item name)))


let clearCart () : string list = []


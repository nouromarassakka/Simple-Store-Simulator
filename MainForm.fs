module MainForm

open System
open System.Drawing
open System.Windows.Forms
open Product
open CartOperations

//   * Add / Remove products by name (uses CartOperations + CartRemoval)
//   * Buttons that open the Catalog, Cart and Checkout forms
//   * Live cart summary at the bottom (updates through cartChanged)
// CartRemoval is NOT opened on purpose: it defines clearCart and
// countInCart too, which would hide the CartOperations versions.

let private rgb r g b = Color.FromArgb(r, g, b)

let private headerColor = rgb 62 39 35
let private accentColor = rgb 121 85 61
let private accentHover = rgb 93 64 45
let private pageColor   = rgb 245 237 224
let private cardColor   = rgb 255 251 245
let private textDark    = rgb 62 39 35
let private textMuted   = rgb 120 98 84
let private priceColor  = rgb 166 94 27
let private softButton  = rgb 232 213 190
let private softHover   = rgb 218 196 168
let private okColor     = rgb 56 118 62
let private errColor    = rgb 168 50 50

let private makeButton (text: string) (bg: Color) (fg: Color) (hover: Color) (x: int) (y: int) (w: int) (h: int) : Button =
    let b =
        new Button(
            Text = text,
            Location = Point(x, y),
            Size = Size(w, h),
            FlatStyle = FlatStyle.Flat,
            BackColor = bg,
            ForeColor = fg,
            Font = new Font("Segoe UI Semibold", 10.0f),
            Cursor = Cursors.Hand
        )
    b.FlatAppearance.BorderSize <- 0
    b.FlatAppearance.MouseOverBackColor <- hover
    b

// Opens a window only once: if it is already open, bring it to the front
let private openOnce (slot: Form ref) (create: unit -> Form) : unit =
    if isNull slot.Value || slot.Value.IsDisposed then
        let f = create ()
        slot.Value <- f
        f.Show()
    else
        slot.Value.BringToFront()
        slot.Value.Activate()

let createMainForm () : Form =
    let form =
        new Form(
            Text = "Simple Store - Main Menu",
            Size = Size(820, 620),
            StartPosition = FormStartPosition.CenterScreen,
            FormBorderStyle = FormBorderStyle.FixedSingle,
            MaximizeBox = false,
            BackColor = pageColor,
            Font = new Font("Segoe UI", 10.0f)
        )

    let catalogSlot : Form ref = ref null
    let cartSlot : Form ref = ref null

    // ---------- header ----------
    let header = new Panel(Dock = DockStyle.Top, Height = 85, BackColor = headerColor)
    let title =
        new Label(
            Text = "Simple Store",
            Font = new Font("Segoe UI Semibold", 20.0f),
            ForeColor = Color.White,
            AutoSize = true,
            Location = Point(25, 12)
        )
    let subtitle =
        new Label(
            Text = "Browse products, manage your cart and check out",
            Font = new Font("Segoe UI", 10.0f),
            ForeColor = rgb 214 196 176,
            AutoSize = true,
            Location = Point(28, 54)
        )
    header.Controls.AddRange([| title :> Control; subtitle :> Control |])

    // ---------- shop card: add / remove by name ----------
    let shopCard = new Panel(Location = Point(30, 110), Size = Size(745, 180), BackColor = cardColor)
    let shopStrip = new Panel(Dock = DockStyle.Left, Width = 6, BackColor = accentColor)

    let shopTitle =
        new Label(
            Text = "Product name (pick from the list or type it)",
            Font = new Font("Segoe UI Semibold", 11.0f),
            ForeColor = textDark,
            AutoSize = true,
            Location = Point(28, 14)
        )

    let productBox =
        new ComboBox(
            Location = Point(28, 48),
            Size = Size(380, 30),
            DropDownStyle = ComboBoxStyle.DropDown,
            Font = new Font("Segoe UI", 11.0f),
            AutoCompleteMode = AutoCompleteMode.SuggestAppend,
            AutoCompleteSource = AutoCompleteSource.ListItems
        )
    for p in getAllProducts () do
        productBox.Items.Add(p.Name) |> ignore

    let addButton       = makeButton "Add to Cart" accentColor Color.White accentHover 28 95 160 38
    let removeOneButton = makeButton "Remove One" softButton textDark softHover 198 95 160 38
    let removeAllButton = makeButton "Remove All" softButton textDark softHover 368 95 160 38

    let statusLabel =
        new Label(
            Text = "",
            Font = new Font("Segoe UI", 10.0f),
            ForeColor = textMuted,
            AutoSize = false,
            Size = Size(690, 30),
            Location = Point(28, 142)
        )

    shopCard.Controls.AddRange(
        [| shopTitle :> Control; productBox :> Control; addButton :> Control
           removeOneButton :> Control; removeAllButton :> Control
           statusLabel :> Control; shopStrip :> Control |]
    )

    // ---------- menu card ----------
    let menuCard = new Panel(Location = Point(30, 305), Size = Size(745, 190), BackColor = cardColor)
    let menuStrip = new Panel(Dock = DockStyle.Left, Width = 6, BackColor = accentColor)

    let menuTitle =
        new Label(
            Text = "Menu",
            Font = new Font("Segoe UI Semibold", 11.0f),
            ForeColor = textDark,
            AutoSize = true,
            Location = Point(28, 12)
        )

    let browseButton   = makeButton "Browse Products" accentColor Color.White accentHover 28 45 330 56
    let cartButton     = makeButton "View Cart" accentColor Color.White accentHover 380 45 330 56
    let checkoutButton = makeButton "Checkout" accentColor Color.White accentHover 28 116 330 56
    let exitButton     = makeButton "Exit" headerColor Color.White accentHover 380 116 330 56

    menuCard.Controls.AddRange(
        [| menuTitle :> Control; browseButton :> Control; cartButton :> Control
           checkoutButton :> Control; exitButton :> Control; menuStrip :> Control |]
    )

    // ---------- live cart summary ----------
    let cartLabel =
        new Label(
            Text = "",
            Font = new Font("Segoe UI Semibold", 12.0f),
            ForeColor = priceColor,
            AutoSize = true,
            Location = Point(32, 512)
        )

    // ---------- helpers ----------
    let setStatus (msg: string) (isError: bool) =
        statusLabel.Text <- msg
        statusLabel.ForeColor <- (if isError then errColor else okColor)

    let refreshCartLabel () =
        let items = getCart ()
        let total = Checkout.calculateTotal items
        cartLabel.Text <- sprintf "Cart: %d item(s)   |   Total: %s" (List.length items) (total.ToString("N2"))

    // Name to show in messages: the catalog spelling if the product exists
    let displayName () : string =
        match searchProduct productBox.Text with
        | Some p -> p.Name
        | None -> productBox.Text.Trim()

    let applyRemoval (result: CartRemoval.RemovalResult) (successMsg: string) =
        match result with
        | CartRemoval.Removed newCart ->
            setCart newCart          // updates the global cart AND fires cartChanged
            setStatus successMsg false
        | CartRemoval.NotInCart name ->
            setStatus (sprintf "'%s' is not in your cart." name) true
        | CartRemoval.InvalidName ->
            setStatus "Please select or enter a product name." true
        | CartRemoval.EmptyCart ->
            setStatus "Your cart is already empty." true

    // ---------- button actions ----------
    addButton.Click.Add(fun _ ->
        match addToCurrentCart productBox.Text with
        | Ok (name, qty) -> setStatus (sprintf "Added %s. You now have %d in your cart." name qty) false
        | Error msg -> setStatus msg true)

    removeOneButton.Click.Add(fun _ ->
        let name = displayName ()
        applyRemoval
            (CartRemoval.removeFromCart productBox.Text (getCart ()))
            (sprintf "Removed one %s from your cart." name))

    removeAllButton.Click.Add(fun _ ->
        let name = displayName ()
        applyRemoval
            (CartRemoval.removeAllOf productBox.Text (getCart ()))
            (sprintf "Removed all %s from your cart." name))

    browseButton.Click.Add(fun _ -> openOnce catalogSlot ProductForm.createProductForm)
    cartButton.Click.Add(fun _ -> openOnce cartSlot CartForm.createCartForm)
    checkoutButton.Click.Add(fun _ -> CheckoutForm.showCheckoutForm ())
    exitButton.Click.Add(fun _ -> form.Close())

    // Clicking a row in the catalog fills the name box here
    ProductForm.onProductSelected <- (fun (p: Product) -> productBox.Text <- p.Name)

    // Keep the cart summary up to date, whoever changes the cart
    let subscription = cartChanged |> Observable.subscribe (fun () -> refreshCartLabel ())
    form.FormClosed.Add(fun _ ->
        subscription.Dispose()
        ProductForm.onProductSelected <- ignore)

    refreshCartLabel ()

    // Pressing Enter in the name box = Add to Cart
    form.AcceptButton <- (addButton :> IButtonControl)

    form.Controls.Add(header)
    form.Controls.Add(shopCard)
    form.Controls.Add(menuCard)
    form.Controls.Add(cartLabel)

    form

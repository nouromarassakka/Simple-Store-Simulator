module CheckoutForm

open System
open System.Drawing
open System.Windows.Forms
open Product
open CartOperations
open Checkout

let private rgb r g b = Color.FromArgb(r, g, b)

let private headerColor = rgb 62 39 35
let private accentColor = rgb 121 85 61
let private accentHover = rgb 93 64 45
let private pageColor   = rgb 245 237 224
let private cardColor   = rgb 255 251 245
let private textDark    = rgb 62 39 35
let private textMuted   = rgb 120 98 84
let private priceColor  = rgb 166 94 27
let private rowAlt      = rgb 250 244 234
let private rowSelected = rgb 232 213 190
let private gridLine    = rgb 230 219 203

// Builds the checkout form for a validated order summary
let createCheckoutForm (summary: OrderSummary) : Form =
    let form =
        new Form(
            Text = "Simple Store - Checkout",
            Size = Size(820, 620),
            MinimumSize = Size(640, 520),
            StartPosition = FormStartPosition.CenterScreen,
            BackColor = pageColor,
            Font = new Font("Segoe UI", 10.0f)
        )

    let header = new Panel(Dock = DockStyle.Top, Height = 85, BackColor = headerColor)
    let title =
        new Label(
            Text = "Checkout",
            Font = new Font("Segoe UI Semibold", 20.0f),
            ForeColor = Color.White,
            AutoSize = true,
            Location = Point(25, 12)
        )
    let subtitle =
        new Label(
            Text = "Review your order and confirm your purchase",
            Font = new Font("Segoe UI", 10.0f),
            ForeColor = rgb 214 196 176,
            AutoSize = true,
            Location = Point(28, 54)
        )
    header.Controls.AddRange([| title :> Control; subtitle :> Control |])

    let grid =
        new DataGridView(
            Dock = DockStyle.Fill,
            BackgroundColor = cardColor,
            BorderStyle = BorderStyle.None,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor = gridLine,
            EnableHeadersVisualStyles = false,
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            ColumnHeadersHeight = 44
        )

    grid.ColumnHeadersDefaultCellStyle.BackColor <- accentColor
    grid.ColumnHeadersDefaultCellStyle.ForeColor <- Color.White
    grid.ColumnHeadersDefaultCellStyle.Font <- new Font("Segoe UI Semibold", 10.5f)
    grid.ColumnHeadersDefaultCellStyle.SelectionBackColor <- accentColor
    grid.ColumnHeadersDefaultCellStyle.Padding <- Padding(12, 0, 0, 0)

    grid.RowTemplate.Height <- 42
    grid.DefaultCellStyle.BackColor <- cardColor
    grid.DefaultCellStyle.ForeColor <- textDark
    grid.DefaultCellStyle.SelectionBackColor <- rowSelected
    grid.DefaultCellStyle.SelectionForeColor <- textDark
    grid.DefaultCellStyle.Padding <- Padding(12, 0, 0, 0)
    grid.AlternatingRowsDefaultCellStyle.BackColor <- rowAlt
    grid.AlternatingRowsDefaultCellStyle.SelectionBackColor <- rowSelected
    grid.AlternatingRowsDefaultCellStyle.SelectionForeColor <- textDark

    grid.Columns.Add("Name", "Product") |> ignore
    grid.Columns.Add("Price", "Unit Price") |> ignore
    grid.Columns.Add("Quantity", "Quantity") |> ignore
    grid.Columns.Add("Subtotal", "Subtotal") |> ignore
    grid.Columns.[0].FillWeight <- 40.0f
    grid.Columns.[1].FillWeight <- 20.0f
    grid.Columns.[2].FillWeight <- 15.0f
    grid.Columns.[3].FillWeight <- 25.0f
    grid.Columns.[0].DefaultCellStyle.Font <- new Font("Segoe UI Semibold", 10.0f)
    grid.Columns.[1].DefaultCellStyle.ForeColor <- priceColor
    grid.Columns.[3].DefaultCellStyle.ForeColor <- priceColor
    grid.Columns.[3].DefaultCellStyle.Font <- new Font("Segoe UI Semibold", 10.0f)
    for c in grid.Columns do
        c.SortMode <- DataGridViewColumnSortMode.NotSortable

    for line in summary.Lines do
        grid.Rows.Add(
            line.Item.Name,
            line.Item.Price.ToString("N2"),
            string line.Quantity,
            line.Subtotal.ToString("N2")
        )
        |> ignore

    let spacer = new Panel(Dock = DockStyle.Bottom, Height = 16, BackColor = pageColor)

    let card = new Panel(Dock = DockStyle.Bottom, Height = 110, BackColor = cardColor)
    let accentStrip = new Panel(Dock = DockStyle.Left, Width = 6, BackColor = accentColor)

    let itemsLabel =
        new Label(
            Text = sprintf "Total items: %d" summary.TotalItems,
            Font = new Font("Segoe UI Semibold", 13.0f),
            ForeColor = textDark,
            AutoSize = true,
            Location = Point(26, 14)
        )
    let distinctLabel =
        new Label(
            Text = sprintf "Different products: %d" (List.length summary.Lines),
            Font = new Font("Segoe UI", 10.5f),
            ForeColor = textMuted,
            AutoSize = true,
            Location = Point(28, 48)
        )
    let totalLabel =
        new Label(
            Text = "Total to pay: " + summary.Total.ToString("N2"),
            Font = new Font("Segoe UI Semibold", 14.0f),
            ForeColor = priceColor,
            AutoSize = true,
            Location = Point(28, 72)
        )
    card.Controls.AddRange(
        [| itemsLabel :> Control; distinctLabel :> Control; totalLabel :> Control; accentStrip :> Control |]
    )

    let body = new Panel(Dock = DockStyle.Fill, Padding = Padding(20, 20, 20, 10), BackColor = pageColor)
    body.Controls.Add(grid)
    body.Controls.Add(spacer)
    body.Controls.Add(card)

    let footer = new Panel(Dock = DockStyle.Bottom, Height = 64, BackColor = cardColor, Padding = Padding(20, 12, 20, 12))

    let statusLabel =
        new Label(
            Text = "Please review your order",
            Dock = DockStyle.Left,
            Width = 300,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = textMuted,
            Font = new Font("Segoe UI", 10.0f)
        )

    let confirmButton =
        new Button(
            Text = "Confirm Purchase",
            Dock = DockStyle.Right,
            Width = 170,
            FlatStyle = FlatStyle.Flat,
            BackColor = accentColor,
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 10.0f),
            Cursor = Cursors.Hand
        )
    confirmButton.FlatAppearance.BorderSize <- 0
    confirmButton.FlatAppearance.MouseOverBackColor <- accentHover

    let cancelButton =
        new Button(
            Text = "Cancel",
            Dock = DockStyle.Right,
            Width = 120,
            FlatStyle = FlatStyle.Flat,
            BackColor = rowSelected,
            ForeColor = textDark,
            Font = new Font("Segoe UI Semibold", 10.0f),
            Cursor = Cursors.Hand
        )
    cancelButton.FlatAppearance.BorderSize <- 0
    cancelButton.Click.Add(fun _ -> form.Close())

    confirmButton.Click.Add(fun _ ->
        match checkout () with
        | Ok confirmed ->
            // Cart has already been cleared by Checkout.checkout
            MessageBox.Show(
                confirmationMessage confirmed,
                "Purchase Confirmed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            )
            |> ignore
            form.Close()
        | Error msg ->
            MessageBox.Show(msg, "Checkout", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            |> ignore
            form.Close())

    // Dock order: the control added first is docked outermost on the right
    footer.Controls.Add(statusLabel)
    footer.Controls.Add(cancelButton)
    footer.Controls.Add(confirmButton)

    form.Controls.Add(body)
    form.Controls.Add(footer)
    form.Controls.Add(header)

    form

// Entry point for the Main Menu: validates the cart first, then opens the form.
let showCheckoutForm () =
    match buildOrderSummary (getCart ()) with
    | Error msg ->
        MessageBox.Show(msg, "Checkout", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        |> ignore
    | Ok summary ->
        let form = createCheckoutForm summary
        form.Show()

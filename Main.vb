Public Class Form1
    ' Variables para almacenar los números
    Private num1 As Double
    Private num2 As Double
    Private num3 As Double

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnCalcular_Click(sender As Object, e As EventArgs) Handles btnCalcular.Click
        ' Validar que los campos no estén vacíos
        If String.IsNullOrWhiteSpace(txtNum1.Text) OrElse
           String.IsNullOrWhiteSpace(txtNum2.Text) OrElse
           String.IsNullOrWhiteSpace(txtNum3.Text) Then
            MessageBox.Show("Por favor, ingrese los tres números.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' Validar que los campos contengan números válidos
        If Not Double.TryParse(txtNum1.Text, num1) OrElse
           Not Double.TryParse(txtNum2.Text, num2) OrElse
           Not Double.TryParse(txtNum3.Text, num3) Then
            MessageBox.Show("Por favor, ingrese valores numéricos válidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' Validar para la división que no haya cero en el divisor
        If (radDividir.Checked OrElse radTodas.Checked) AndAlso (num2 = 0 OrElse num3 = 0) Then
            MessageBox.Show("No se puede dividir entre cero. Por favor, ingrese valores diferentes de cero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' Realizar las operaciones según la opción seleccionada
        If radSumar.Checked Then
            MostrarResultado("Suma", Sumar())
        ElseIf radRestar.Checked Then
            MostrarResultado("Resta", Restar())
        ElseIf radMultiplicar.Checked Then
            MostrarResultado("Multiplicación", Multiplicar())
        ElseIf radDividir.Checked Then
            MostrarResultado("División", Dividir())
        ElseIf radTodas.Checked Then
            MostrarTodas()
        End If
    End Sub

    ' Función para sumar los tres números
    Private Function Sumar() As Double
        Return num1 + num2 + num3
    End Function

    ' Función para restar los tres números (num1 - num2 - num3)
    Private Function Restar() As Double
        Return num1 - num2 - num3
    End Function

    ' Función para multiplicar los tres números
    Private Function Multiplicar() As Double
        Return num1 * num2 * num3
    End Function

    ' Función para dividir los tres números (num1 / num2 / num3)
    Private Function Dividir() As Double
        Return num1 / num2 / num3
    End Function

    ' Procedimiento para mostrar un resultado individual
    Private Sub MostrarResultado(operacion As String, resultado As Double)
        txtResultado.Text = $"{operacion}: {resultado.ToString("N2")}"
    End Sub

    ' Procedimiento para mostrar todas las operaciones
    Private Sub MostrarTodas()
        Dim resultados As String = "RESULTADOS DE TODAS LAS OPERACIONES:" & Environment.NewLine & Environment.NewLine
        resultados &= $"Suma: {Sumar().ToString("N2")}" & Environment.NewLine
        resultados &= $"Resta: {Restar().ToString("N2")}" & Environment.NewLine
        resultados &= $"Multiplicación: {Multiplicar().ToString("N2")}" & Environment.NewLine
        resultados &= $"División: {Dividir().ToString("N2")}"

        txtResultado.Text = resultados
    End Sub

    ' Evento para el botón "Limpiar"
    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        txtNum1.Clear()
        txtNum2.Clear()
        txtNum3.Clear()
        txtResultado.Clear()
        radSumar.Checked = True
        txtNum1.Focus()
    End Sub

    ' Evento para el botón "Salir"
    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        Me.Close()
    End Sub

    ' Evento cuando se presiona Enter en un campo de texto
    Private Sub txtNum_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNum1.KeyPress, txtNum2.KeyPress, txtNum3.KeyPress
        ' Permitir números, punto decimal, control de borrado y signo negativo
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "." AndAlso e.KeyChar <> ControlChars.Back AndAlso e.KeyChar <> "-" Then
            e.Handled = True
        End If

        ' Permitir solo un punto decimal
        If e.KeyChar = "." AndAlso DirectCast(sender, TextBox).Text.Contains(".") Then
            e.Handled = True
        End If

        ' Permitir solo un signo negativo al inicio
        If e.KeyChar = "-" AndAlso DirectCast(sender, TextBox).SelectionStart <> 0 Then
            e.Handled = True
        End If
    End Sub

    Private Sub btnAceptar_Click(sender As Object, e As EventArgs)

    End Sub
End Class

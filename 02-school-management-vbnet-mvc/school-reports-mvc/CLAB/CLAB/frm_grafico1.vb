Public Class frm_grafico1
    Private Sub frm_grafico1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Datos de ejemplo
        Dim ventas As New Dictionary(Of String, Integer) From {
            {"Enero", 25000},
            {"Febrero", 30000},
            {"Marzo", 28000},
            {"Abril", 32000},
            {"Mayo", 35000},
            {"Junio", 40000}
        }

        ' Crear serie "Ventas"
        Chart1.Series.Add("Ventas")

        ' Agregar datos al gráfico
        For Each kvp As KeyValuePair(Of String, Integer) In ventas
            Chart1.Series("Ventas").Points.AddXY(kvp.Key, kvp.Value)
        Next

        ' Configurar gráfico
        Chart1.Series("Ventas").ChartType = DataVisualization.Charting.SeriesChartType.Bar
        Chart1.ChartAreas(0).AxisX.Title = "Mes"
        Chart1.ChartAreas(0).AxisY.Title = "Ventas ($)"
    End Sub
End Class

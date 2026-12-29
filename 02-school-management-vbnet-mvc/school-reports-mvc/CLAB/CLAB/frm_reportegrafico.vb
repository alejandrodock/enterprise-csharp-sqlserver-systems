
Imports MODELO
Imports CONTROLADOR

Imports System.Windows.Forms
Imports System.Data.SqlClient

Public Class frm_reportegrafico
    Dim DA As SqlDataAdapter
    Dim DS As DataSet

    Public cn As New SqlConnection
    ' Configure SQL Authentication via environment variables if not using Integrated Security
    Public Function TipoGrafico(ByVal grafico As DataVisualization.Charting.SeriesChartType)
        Try
            conectado()
            Dim Sql As String = "Select  gestion = count(gestion), tipo From dbo.Matriculacion group by tipo"
            Dim cmd As New SqlCommand(Sql, cn)
            cmd.CommandType = CommandType.Text
            Dim da As New SqlDataAdapter(cmd)
            Dim dt As New DataTable
            da.Fill(dt)

            'limpiar los puntos X Y
            Chart1.Series(0).Points.Clear()
            'valores de grafico
            Chart1.Series(0).IsValueShownAsLabel = True
            'tipo de grafico
            Chart1.Series(0).ChartType = grafico

            'Chart1.Series(0).MarkerSize = 15
            Chart1.ChartAreas(0).AxisX.MajorGrid.Interval = 2
            Chart1.ChartAreas(0).AxisX.MinorGrid.Interval = 1

            Chart1.Series(0)("PieLabelStyle") = "Inside"
            Chart1.Series(0)("PieDrawingStyle") = "Concave"

            'forma 3 D
            Chart1.ChartAreas(0).Area3DStyle.Enable3D = True
            'definor color grafico
            Chart1.Series(0).Color = Color.RoyalBlue
            'valor de los ejes X Y
            Chart1.Series(0).XValueMember = "tipo"
            Chart1.Series(0).YValueMembers = "gestion"

            Chart1.Series(0)("DrawingStyle") = "Wedge"
            Chart1.Series(0)("PointWidth") = "0.6"
            Chart1.BorderSkin.SkinStyle = DataVisualization.Charting.BorderSkinStyle.Emboss

            'label
            Chart1.Series(0).IsValueShownAsLabel = True
            'Chart1.Series(0).LabelFormat = "P0"
            Chart1.Series(0)("LabelStyle") = "Bottom"
            Chart1.Series(0).Font = New Font("Times New Roman", 7)

            'fondo chart
            Chart1.BackColor = Color.White
            Chart1.BackSecondaryColor = Color.SkyBlue
            Chart1.BackGradientStyle = DataVisualization.Charting.GradientStyle.TopBottom

            'fondo area
            Chart1.ChartAreas(0).BackColor = Color.White
            Chart1.ChartAreas(0).BackSecondaryColor = Color.SkyBlue
            Chart1.ChartAreas(0).BackGradientStyle = DataVisualization.Charting.GradientStyle.DiagonalLeft
            Chart1.ChartAreas(0).ShadowOffset = 3

            'grid line
            Chart1.ChartAreas(0).AxisX.MajorGrid.LineDashStyle = DataVisualization.Charting.ChartDashStyle.NotSet
            Chart1.ChartAreas(0).AxisX.MinorGrid.LineDashStyle = DataVisualization.Charting.ChartDashStyle.NotSet
            Chart1.ChartAreas(0).AxisY.MajorGrid.LineDashStyle = DataVisualization.Charting.ChartDashStyle.NotSet
            Chart1.ChartAreas(0).AxisY.MinorGrid.LineDashStyle = DataVisualization.Charting.ChartDashStyle.NotSet

            'axis
            Chart1.ChartAreas(0).AxisX.LabelStyle.Font = New Font("Arial", 8)
            Chart1.ChartAreas(0).AxisY.LabelStyle.Font = New Font("Arial", 8)
            'Chart1.ChartAreas(0).AxisY.LabelStyle.Format = "P0" 'porcentaje con cero decimales

            Chart1.DataSource = dt

            desconectado()
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try

    End Function
    Private Sub btnCargar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCargar.Click
        Select Case cboGrafico.SelectedIndex
            Case 0
                TipoGrafico(DataVisualization.Charting.SeriesChartType.Pie)
            Case 1
                TipoGrafico(DataVisualization.Charting.SeriesChartType.Line)
            Case 2
                TipoGrafico(DataVisualization.Charting.SeriesChartType.Point)
            Case 3
                TipoGrafico(DataVisualization.Charting.SeriesChartType.Bar)
            Case 4
                TipoGrafico(DataVisualization.Charting.SeriesChartType.Polar)
            Case 5
                TipoGrafico(DataVisualization.Charting.SeriesChartType.Range)
            Case 6
                TipoGrafico(DataVisualization.Charting.SeriesChartType.Renko)
            Case 7
                TipoGrafico(DataVisualization.Charting.SeriesChartType.SplineArea)
            Case 8
                TipoGrafico(DataVisualization.Charting.SeriesChartType.StackedBar)
            Case 9
                TipoGrafico(DataVisualization.Charting.SeriesChartType.RangeColumn)
            Case 10
                TipoGrafico(DataVisualization.Charting.SeriesChartType.ThreeLineBreak)
            Case 11
                TipoGrafico(DataVisualization.Charting.SeriesChartType.BoxPlot)
            Case 12
                TipoGrafico(DataVisualization.Charting.SeriesChartType.Pyramid)
            Case 13
                TipoGrafico(DataVisualization.Charting.SeriesChartType.StackedColumn100)
            Case 14
                TipoGrafico(DataVisualization.Charting.SeriesChartType.PointAndFigure)
            Case 15
                TipoGrafico(DataVisualization.Charting.SeriesChartType.Area)
            Case 16
                TipoGrafico(DataVisualization.Charting.SeriesChartType.RangeBar)
            Case 17
                TipoGrafico(DataVisualization.Charting.SeriesChartType.StepLine)
            Case 18
                TipoGrafico(DataVisualization.Charting.SeriesChartType.BoxPlot)
            Case 19
                TipoGrafico(DataVisualization.Charting.SeriesChartType.Kagi)
            Case 20
                TipoGrafico(DataVisualization.Charting.SeriesChartType.Bubble)
            Case 21
                TipoGrafico(DataVisualization.Charting.SeriesChartType.Candlestick)
            Case 22
                TipoGrafico(DataVisualization.Charting.SeriesChartType.Doughnut)
            Case 23
                TipoGrafico(DataVisualization.Charting.SeriesChartType.Funnel)
            Case 24
                TipoGrafico(DataVisualization.Charting.SeriesChartType.FastLine)
            Case 25
                TipoGrafico(DataVisualization.Charting.SeriesChartType.Stock)
            Case 26
                TipoGrafico(DataVisualization.Charting.SeriesChartType.Column)
            Case Else
                TipoGrafico(DataVisualization.Charting.SeriesChartType.Radar)
        End Select
    End Sub




    Public Function TipoGrafico1(ByVal grafico As DataVisualization.Charting.SeriesChartType)
        Try
            ' Datos de ejemplo
            Dim ventas As New Dictionary(Of String, Integer) From {
            {"Enero", 25000},
            {"Febrero", 30000},
            {"Marzo", 28000},
            {"Abril", 32000},
            {"Mayo", 35000},
            {"Junio", 40000}
        }

            ' Agregar datos al gráfico
            Chart1.Series.Clear() ' Limpiar series existentes
            For Each kvp As KeyValuePair(Of String, Integer) In ventas
                Chart1.Series.Add("Ventas").Points.AddXY(kvp.Key, kvp.Value)
            Next

            ' Configurar gráfico
            Chart1.Series("Ventas").ChartType = grafico
            Chart1.ChartAreas(0).AxisX.Title = "Mes"
            Chart1.ChartAreas(0).AxisY.Title = "Ventas ($)"

            ' Otras configuraciones de estilo, si es necesario

            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Sub frm_RptGraficoMatriculaGestion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Chart1.Titles.Add("Graficando La evaluacion de Matriculacion")
    End Sub
    Public Function conectado()
        Try
            cn = New SqlConnection("Data Source=.\SQLEXPRESS;Initial Catalog=ESCUELA;Integrated Security=True")
            cn.Open()
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False

        End Try
    End Function

    Public Function desconectado()
        Try
            If cn.State = ConnectionState.Open Then
                cn.Close()
                Return False
            Else
                Return False
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False

        End Try
    End Function

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        Me.Close()
    End Sub
End Class

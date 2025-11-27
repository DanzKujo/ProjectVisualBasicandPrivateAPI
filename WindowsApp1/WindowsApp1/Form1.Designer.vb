Imports System
Imports System.Drawing
Imports System.Linq
Imports System.Text
Imports System.Windows.Forms
Imports System.IO
Imports System.Net
Imports System.Data
Imports System.Web
Imports System.Type
Imports Microsoft.SqlServer
Imports Newtonsoft.Json.Linq

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.NIF = New System.Windows.Forms.TextBox()
        Me.Telefone = New System.Windows.Forms.TextBox()
        Me.NomeEmpresa = New System.Windows.Forms.TextBox()
        Me.Email = New System.Windows.Forms.TextBox()
        Me.Nome = New System.Windows.Forms.TextBox()
        Me.Gama = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.codpais = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'NIF
        '
        Me.NIF.Location = New System.Drawing.Point(446, 234)
        Me.NIF.Name = "NIF"
        Me.NIF.Size = New System.Drawing.Size(187, 20)
        Me.NIF.TabIndex = 0
        '
        'Telefone
        '
        Me.Telefone.Location = New System.Drawing.Point(446, 316)
        Me.Telefone.Name = "Telefone"
        Me.Telefone.Size = New System.Drawing.Size(187, 20)
        Me.Telefone.TabIndex = 1
        '
        'NomeEmpresa
        '
        Me.NomeEmpresa.Location = New System.Drawing.Point(159, 234)
        Me.NomeEmpresa.Name = "NomeEmpresa"
        Me.NomeEmpresa.Size = New System.Drawing.Size(189, 20)
        Me.NomeEmpresa.TabIndex = 2
        '
        'Email
        '
        Me.Email.Location = New System.Drawing.Point(446, 143)
        Me.Email.Name = "Email"
        Me.Email.Size = New System.Drawing.Size(187, 20)
        Me.Email.TabIndex = 3
        '
        'Nome
        '
        Me.Nome.Location = New System.Drawing.Point(159, 143)
        Me.Nome.Name = "Nome"
        Me.Nome.Size = New System.Drawing.Size(189, 20)
        Me.Nome.TabIndex = 5
        '
        'Gama
        '
        Me.Gama.Location = New System.Drawing.Point(314, 42)
        Me.Gama.Name = "Gama"
        Me.Gama.Size = New System.Drawing.Size(160, 20)
        Me.Gama.TabIndex = 6
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(372, 26)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(35, 13)
        Me.Label1.TabIndex = 7
        Me.Label1.Text = "Gama"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(226, 127)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(35, 13)
        Me.Label2.TabIndex = 8
        Me.Label2.Text = "Nome"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(518, 127)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(32, 13)
        Me.Label4.TabIndex = 10
        Me.Label4.Text = "Email"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(526, 218)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(24, 13)
        Me.Label5.TabIndex = 11
        Me.Label5.Text = "NIF"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(518, 300)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(49, 13)
        Me.Label6.TabIndex = 12
        Me.Label6.Text = "Telefone"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(210, 218)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(76, 13)
        Me.Label7.TabIndex = 13
        Me.Label7.Text = "NomeEmpresa"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(314, 367)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(160, 57)
        Me.Button1.TabIndex = 14
        Me.Button1.Text = "Button1"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(231, 300)
        Me.Label3.Name = "Label3"
        Me.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label3.Size = New System.Drawing.Size(27, 13)
        Me.Label3.TabIndex = 16
        Me.Label3.Text = "Pais"
        '
        'Pais
        '
        Me.codpais.Location = New System.Drawing.Point(159, 316)
        Me.codpais.Name = "Pais"
        Me.codpais.Size = New System.Drawing.Size(187, 20)
        Me.codpais.TabIndex = 15
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(788, 436)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.codpais)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Gama)
        Me.Controls.Add(Me.Nome)
        Me.Controls.Add(Me.Email)
        Me.Controls.Add(Me.NomeEmpresa)
        Me.Controls.Add(Me.Telefone)
        Me.Controls.Add(Me.NIF)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents NIF As TextBox
    Friend WithEvents Telefone As TextBox
    Friend WithEvents NomeEmpresa As TextBox
    Friend WithEvents Email As TextBox
    Friend WithEvents Nome As TextBox
    Friend WithEvents Gama As TextBox
    Friend WithEvents codpais As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Button1 As Button

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim username = ""
        Dim Nome = ""
        Dim Email = "" 'private email
        Dim ncont = 'ncont or nif
        Dim codpais = "Portugal"
        Dim serviceId = 'private service id

        AllData(Nome, Email, ncont, codpais, serviceId, username)

    End Sub


    Public Function AllData(ByVal nome, ByVal email, ByVal ncont, ByVal codpais, ByVal serviceId, ByVal username)

        Dim interfaceParameters = New With {.nome = nome, .email = email, .ncont = ncont, .codpais = codpais}
        Dim interfaceParameters3 = New With {.serviceId = serviceId, .ncont = ncont, .email = email}

        Dim parameterToSend = interfaceParameters

        Dim parameter3ToSend = interfaceParameters3

        Dim parameter2ToSend = Nothing

        Dim MySubmitData = SubmitData(parameterToSend)
        Dim MyGetData = GetData(parameter3ToSend)
        Dim MyTreatData = TreatData(nome, email, ncont, codpais, serviceId)

        Dim requestResult As Object = SubmitData(interfaceParameters)
        Dim requestResult3 As Object = TreatData(interfaceParameters.nome, interfaceParameters.email, interfaceParameters.ncont, interfaceParameters.codpais, interfaceParameters3.serviceId)

        Dim Request As Object = String.Format("Request: {0}", Newtonsoft.Json.JsonConvert.SerializeObject(interfaceParameters))

        If requestResult.code = 0 Then

            If requestResult3 = True Then

                Dim Response As Object = String.Format("ResultadoDaComparacao(true=Sucesso, false = Insucesso): {0}", Newtonsoft.Json.JsonConvert.SerializeObject(requestResult3))

                Dim sucesso1 = New With {.status = "SUCESSO"}
                Dim Status As Object = String.Format("Status : {0}", Newtonsoft.Json.JsonConvert.SerializeObject(sucesso1))
                Dim code As Object = Request + System.Environment.NewLine + Response + System.Environment.NewLine + Status
                Dim interfaceParameters5 = New With {.code = code, .user = username}
                Dim SucessoData As Object = LogData(interfaceParameters5)

            Else
                If requestResult3 = False Then

                    Dim Response As Object = String.Format("ResultadoDaComparacao(true=Sucesso, false = Insucesso): {0}", Newtonsoft.Json.JsonConvert.SerializeObject(requestResult3))

                    Dim insucesso1 = New With {.status = "INSUCESSO"}
                    Dim Status As Object = String.Format("Status: {0}", Newtonsoft.Json.JsonConvert.SerializeObject(insucesso1))
                    Dim code As Object = Request + System.Environment.NewLine + Response + System.Environment.NewLine + Status
                    Dim interfaceParameters4 = New With {.code = code, .user = username}
                    Dim InsucessoData As Object = LogData(interfaceParameters4)

                End If
            End If
        End If

        If requestResult3 = True Then

            parameter2ToSend = interfaceParameters5

        Else

            If requestResult3 = False Then

                parameter2ToSend = interfaceParameters4

            End If
        End If

        Dim MyLogData = LogData(parameter2ToSend)

    End Function

    Public Function SubmitData(ByVal parameterToSend)

        Dim url As String = 'private api subscription link
        Dim SubscricaoResult = New With {.code = 0, .data = "", .message = ""}
        Dim methodType As String = "PUT"

        Dim data As String = ""
        For Each prop In parameterToSend.GetType().GetProperties()
            data = data + String.Format("{0}={1}&", prop.Name, prop.GetValue(parameterToSend))
        Next

        'Remove last '&' from string
        If data <> "" Then
            data = data.Trim().Remove(data.Length - 1)
        End If

        Try

            Dim request As System.Net.HttpWebRequest = DirectCast(System.Net.HttpWebRequest.Create(url), System.Net.HttpWebRequest)
            request.Method = methodType

            Dim str As String = data

            request.ContentType = "application/x-www-form-urlencoded"
            request.Accept = "*/*"
            request.ContentLength = str.Length

            Dim requestWriter As System.IO.StreamWriter = New System.IO.StreamWriter(request.GetRequestStream())
            requestWriter.Write(str)
            requestWriter.Close()

            Dim response As System.Net.HttpWebResponse = DirectCast(request.GetResponse(), System.Net.HttpWebResponse)
            Dim responseContent = New System.IO.StreamReader(response.GetResponseStream()).ReadToEnd()

            SubscricaoResult = Newtonsoft.Json.JsonConvert.DeserializeAnonymousType(responseContent, SubscricaoResult)

        Catch ex As Exception

        End Try

        Return SubscricaoResult

    End Function

    Public Function GetData(ByVal Parameter3toSend)

        Dim url As String = 'private api validateservice link
        Dim DataResult = New With {.code = 0, .data = "", .message = ""}
        Dim methodType As String = "POST"

        Dim data As String = ""
        For Each prop In Parameter3toSend.GetType().GetProperties()
            data = data + String.Format("{0}={1}&", prop.Name, prop.GetValue(Parameter3toSend))
        Next

        'Remove last '&' from string
        If data <> "" Then
            data = data.Trim().Remove(data.Length - 1)
        End If

        Try

            Dim request As System.Net.HttpWebRequest = DirectCast(System.Net.HttpWebRequest.Create(url), System.Net.HttpWebRequest)
            request.Method = methodType

            Dim DataGet As String = data

            request.ContentType = "application/x-www-form-urlencoded"
            request.Accept = "*/*"
            request.ContentLength = DataGet.Length

            Dim requestWriter As System.IO.StreamWriter = New System.IO.StreamWriter(request.GetRequestStream())
            requestWriter.Write(DataGet)
            requestWriter.Close()

            Dim response As System.Net.HttpWebResponse = DirectCast(request.GetResponse(), System.Net.HttpWebResponse)
            Dim responseContent = New System.IO.StreamReader(response.GetResponseStream()).ReadToEnd()

            DataResult = Newtonsoft.Json.JsonConvert.DeserializeAnonymousType(responseContent, DataResult)
        Catch ex As Exception

        End Try

        Return DataResult

    End Function

    Public Function TreatData(ByVal nome, ByVal email, ByVal ncont, ByVal codpais, ByVal serviceId)


        Dim ComparisonValue As Boolean = False
        Dim DadosRequestLast As Object = ""

        Try

            Dim interfaceParameters = New With {.nome = nome, .email = email, .ncont = ncont, .codpais = codpais}
            Dim interfaceParameters3 = New With {.serviceId = serviceId, .ncont = ncont, .email = email}
            Dim requestResult2 As Object = GetData(interfaceParameters3)

            Dim DataTable1 As Object = requestResult2.data
            Dim jsonObject As Newtonsoft.Json.Linq.JObject = Newtonsoft.Json.Linq.JObject.Parse(DataTable1)
            Dim jsonarrayClient As Newtonsoft.Json.Linq.JArray = Newtonsoft.Json.Linq.JArray.Parse(jsonObject.SelectToken("client")("Table").ToString)
            Dim jsonarrayInstalation As Newtonsoft.Json.Linq.JArray = Newtonsoft.Json.Linq.JArray.Parse(jsonObject.SelectToken("instalation")("Table").ToString)
            Dim jsonarrayEntity As Newtonsoft.Json.Linq.JArray = Newtonsoft.Json.Linq.JArray.Parse(jsonObject.SelectToken("entity")("Table").ToString)


            Dim nomeGetDataClient As String = ""
            Dim emailGetDataClient As String = ""
            Dim ncontGetDataClient As Integer = Nothing
            Dim paisGetDataClient As String = ""

            Dim nomeGetDataInstalation As String = ""
            Dim emailGetDataInstalation As String = ""
            Dim paisGetDataInstalation As String = ""

            Dim nomeGetDataEntity As String = ""
            Dim emailGetDataEntity As String = ""
            Dim ncontGetDataEntity As Integer = Nothing
            Dim paisGetDataEntity As String = ""

            For Each item As Newtonsoft.Json.Linq.JObject In jsonarrayClient

                nomeGetDataClient = item.SelectToken("nome")
                emailGetDataClient = item.SelectToken("email")
                ncontGetDataClient = item.SelectToken("ncont")
                paisGetDataClient = item.SelectToken("u_paismora")

            Next

            For Each item As Newtonsoft.Json.Linq.JObject In jsonarrayInstalation

                nomeGetDataInstalation = item.SelectToken("nome")
                emailGetDataInstalation = item.SelectToken("email")
                paisGetDataInstalation = item.SelectToken("u_paismora")

            Next

            For Each item As Newtonsoft.Json.Linq.JObject In jsonarrayEntity

                nomeGetDataEntity = item.SelectToken("nome")
                emailGetDataEntity = item.SelectToken("email")
                ncontGetDataEntity = item.SelectToken("ncont")
                paisGetDataEntity = item.SelectToken("u_paismora")

            Next

            Dim DadosClient = New With {.nomeDadosClient = nomeGetDataClient, .emailDadosClient = emailGetDataClient, .ncontDadosClient = ncontGetDataClient, .codpaisDadosClient = paisGetDataClient}
            Dim DadosInstalation = New With {.nomeDadosInstalation = nomeGetDataInstalation, .emailDadosInstalation = emailGetDataInstalation, .codpaisDadosInstalation = paisGetDataInstalation}
            Dim DadosEntity = New With {.nomeDadosEntity = nomeGetDataEntity, .emailDadosEntity = emailGetDataEntity, .ncontDadosEntity = ncontGetDataEntity, .codpaisDadosEntity = paisGetDataEntity}

            Dim nomeconfirmation As String = ""
            Dim emailconfirmation As String = ""
            Dim ncontconfirmation As Integer = Nothing
            Dim codpaisconfirmation As String = ""

            If DadosClient.nomeDadosClient & DadosInstalation.nomeDadosInstalation & DadosEntity.nomeDadosEntity = interfaceParameters.nome & interfaceParameters.nome & interfaceParameters.nome Then

                nomeconfirmation = nome

            End If

            If DadosClient.emailDadosClient & DadosInstalation.emailDadosInstalation & DadosEntity.emailDadosEntity = interfaceParameters.email & interfaceParameters.email & interfaceParameters.email Then

                emailconfirmation = email

            End If

            If DadosClient.ncontDadosClient & DadosEntity.ncontDadosEntity = interfaceParameters.ncont & interfaceParameters.ncont Then

                ncontconfirmation = ncont

            End If

            If DadosClient.codpaisDadosClient & DadosInstalation.codpaisDadosInstalation & DadosEntity.codpaisDadosEntity = interfaceParameters.codpais & interfaceParameters.codpais & interfaceParameters.codpais Then

                codpaisconfirmation = codpais

            End If

            Dim DadosRequest As Object = New With {.nome = nome, .email = emailconfirmation, .ncont = ncontconfirmation, .codpais = codpaisconfirmation}

            If interfaceParameters.nome & interfaceParameters.email & interfaceParameters.ncont & interfaceParameters.codpais = DadosRequest.nome & DadosRequest.email & DadosRequest.ncont & DadosRequest.codpais Then

                ComparisonValue = True

            End If

            DadosRequestLast = DadosRequest

        Catch ex As Exception

        End Try

        Return ComparisonValue
        Return DadosRequestLast

    End Function

    Public Function LogData(ByVal parameter2ToSend)

        Dim url As String = 'website link
        Dim LogResult = New With {.code = 0}
        Dim methodType As String = "POST"
        Dim data2 As String = String.Format("{0}", System.Net.WebUtility.UrlEncode(Newtonsoft.Json.JsonConvert.SerializeObject(parameter2ToSend)))

        Try

            Dim request As System.Net.WebRequest = System.Net.WebRequest.Create(url)
            request.Method = methodType

            Dim PostData As String = data2

            request.ContentType = "application/x-www-form-urlencoded;charset=utf-8"
            request.ContentLength = PostData.Length

            Dim requestWriter As System.IO.StreamWriter = New System.IO.StreamWriter(request.GetRequestStream())
            requestWriter.Write(PostData)
            requestWriter.Close()

            Dim response As System.Net.HttpWebResponse = DirectCast(request.GetResponse(), System.Net.HttpWebResponse)
            Dim responseContent = New System.IO.StreamReader(response.GetResponseStream()).ReadToEnd()

        Catch ex As Exception

        End Try

        Return LogResult

    End Function

    Private Sub Nome_TextChanged(sender As Object, e As EventArgs) Handles Nome.TextChanged

    End Sub

    Private Sub Email_TextChanged(sender As Object, e As EventArgs) Handles Email.TextChanged

    End Sub

    Private Sub NomeEmpresa_TextChanged(sender As Object, e As EventArgs) Handles NomeEmpresa.TextChanged

    End Sub

    Private Sub NIF_TextChanged(sender As Object, e As EventArgs) Handles NIF.TextChanged

    End Sub

    Private Sub Telefone_TextChanged(sender As Object, e As EventArgs) Handles Telefone.TextChanged

    End Sub

    Private Sub Gama_TextChanged_1(sender As Object, e As EventArgs) Handles Gama.TextChanged

    End Sub

    Private Sub codpais_TextChanged_1(sender As Object, e As EventArgs) Handles codpais.TextChanged

    End Sub
End Class

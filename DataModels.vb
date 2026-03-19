Public Class HospitalBill
    Public Property PatientName As String
    Public Property WardType As String ' General, Semi-Private, Private
    Public Property IncludesLab As Boolean
    Public Property IncludesXRay As Boolean
    Public Property IncludesSurgery As Boolean

    Public ReadOnly Property WardCharge As Decimal
        Get
            Select Case WardType
                Case "General" : Return 200
                Case "Semi-Private" : Return 350
                Case "Private" : Return 500
                Case Else : Return 0
            End Select
        End Get
    End Property

    Public ReadOnly Property AdditionalServicesCharge As Decimal
        Get
            Dim total As Decimal = 0
            If IncludesLab Then total += 150
            If IncludesXRay Then total += 100
            If IncludesSurgery Then total += 1000
            Return total
        End Get
    End Property

    Public ReadOnly Property SubTotal As Decimal
        Get
            Return WardCharge + AdditionalServicesCharge
        End Get
    End Property

    Public ReadOnly Property VATAmount As Decimal
        Get
            Return SubTotal * 0.12D
        End Get
    End Property

    Public ReadOnly Property TotalBill As Decimal
        Get
            Return SubTotal + VATAmount
        End Get
    End Property

    Public ReadOnly Property IsPremiumBilling As Boolean
        Get
            Return TotalBill > 5000
        End Get
    End Property
End Class

Public Class StudentLoan
    Public Property StudentName As String
    Public Property GPA As Double
    Public Property AnnualIncome As Decimal
    Public Property LoanAmount As Decimal

    Public ReadOnly Property IsEligible As Boolean
        Get
            Return GPA >= 2.5 AndAlso AnnualIncome < 40000
        End Get
    End Property

    ' Formula: M = Pr(1+r)^n / ((1+r)^n - 1)
    ' r = 0.08 / 12, n = 60
    Public ReadOnly Property MonthlyRepayment As Decimal
        Get
            If Not IsEligible Then Return 0
            Dim P As Double = CDbl(LoanAmount)
            Dim r As Double = 0.08 / 12
            Dim n As Integer = 60
            Dim M As Double = (P * r * Math.Pow(1 + r, n)) / (Math.Pow(1 + r, n) - 1)
            Return CDec(M)
        End Get
    End Property

    Public ReadOnly Property TotalRepayment As Decimal
        Get
            Return MonthlyRepayment * 60
        End Get
    End Property
End Class

Public Module SharedData
    Public Property HospitalRecords As New List(Of HospitalBill)
    Public Property StudentLoanRecords As New List(Of StudentLoan)
End Module

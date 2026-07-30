Imports System.Security.Cryptography
Imports System.Text
Imports System.Net
Imports System.IO
Imports System.Reflection
Imports System.ComponentModel
Public Class Cls_CheckLTDUOC
    Private _ToKen As String
    Private _Url As String = "http://daotao.duocquocgia.com.vn/"
    Private _user As String
    Private _Pass As String
    Private _Value As String
    Private _Out As String
    Sub New(Optional Url As String = "http://daotao.duocquocgia.com.vn/", Optional User As String = "", Optional pas As String = "")
        _Url = Url
        _user = User
        _Pass = pas
    End Sub
#Region "Check Thong tuyen"
    Function Lay_Phien_Lam_Viec() As Boolean
        _Value = CreateJSon("api/tai_khoan/dang_nhap", AsetContentJSon("usr", _user, "pwd", _Pass))
        _ToKen = getByKey("token", _Value)
        Return _ToKen <> ""
    End Function
#Region "Tao đơn thuốc"
    ''' <summary>
    ''' Them moi don thuoc
    ''' </summary>
    ''' <param name="dt">Cấu trúc đơn thuốc</param>
    ''' <returns>mã đơn thuốc trên hệ thống Dược quốc gia</returns>
    ''' <remarks></remarks>
    Function Them_Don(dt As DonThuocCoSo) As OutResult
        Dim rs As New OutResult

        rs.Data = CreateJSon("api/lien_thong/don_thuoc", dt.ToJSon, _ToKen, "POST")
        rs.Value = getByKey("ma_don_thuoc_quoc_gia", rs.Data)
        rs.Msg = rs.Data
        Return rs
    End Function
    ''' <summary>
    ''' Xóa đơn trên cổng
    ''' </summary>
    ''' <param name="ma_Don_Cong">mã đơn thuốc trên hệ thống Dược quốc gia</param>
    ''' <returns>True: xóa thành công, False :thất bại</returns>
    ''' <remarks></remarks>
    Function Xoa_Don(ma_Don_Cong As String) As OutResult
        Dim rs As New OutResult
        rs.Data = CreateJSon("api/don_thuoc/" & ma_Don_Cong, ma_Don_Cong, _ToKen, "DELETE")
        rs.Value = getByKey("ma_don_thuoc_quoc_gia", rs.Data)
        rs.Key = getByKey("code", rs.Data)
        rs.Msg = rs.Data
        Return rs
    End Function
    Function Xem_Don(ma_Don_Cong As String) As String
        Dim mKQ As String = CreateJSon("api/don_thuoc/" & ma_Don_Cong, "", _ToKen, "GET")
        Return mKQ
    End Function
#End Region
#Region "Tạo hóa đơn"
    ''' <summary>
    ''' Them hoa don
    ''' </summary>
    ''' <param name="dt">Cau truc hoa don ban</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Function Them_Hoa_Don(dt As Hoa_Don) As OutResult
        Dim rs As New OutResult
        rs.Data = CreateJSon("api/lien_thong/hoa_don", dt.ToJSon, _ToKen, "POST")
        rs.Value = getByKey("ma_hoa_don_quoc_gia", rs.Data)
        rs.Msg = rs.Data
        Return rs
    End Function
    ''' <summary>
    ''' Xóa đơn trên cổng
    ''' </summary>
    ''' <param name="ma_hoa_don">mã hoa don trên hệ thống Dược quốc gia</param>
    ''' <returns>True: xóa thành công, False :thất bại</returns>
    ''' <remarks></remarks>
    Function Xoa_Hoa_Don(ma_co_so As String, ma_hoa_don As String) As OutResult
        Dim rs As New OutResult
        rs.Data = CreateJSon("api/lien_thong/hoa_don/" & ma_co_so & "/" & ma_hoa_don, ma_hoa_don, _ToKen, "DELETE")
        rs.Value = getByKey("code", rs.Data)
        rs.Msg = rs.Data
        Return rs
    End Function
    Function Xem_Hoa_Don(ma_hoa_don As String) As String
        Dim mKQ As String = CreateJSon("api/hoa_don/" & ma_hoa_don, "", _ToKen, "GET")
        Return mKQ
    End Function
#End Region
#Region "Tạo phiếu nhập"
    Function Them_Phieu_Nhap(dt As Phieu_Nhap) As OutResult
        Dim rs As New OutResult
        rs.Data = CreateJSon("api/lien_thong/phieu_nhap", dt.ToJSon, _ToKen, "POST")
        rs.Value = getByKey("ma_phieu_nhap_quoc_gia", rs.Data)
        rs.Msg = rs.Data
        Return rs
    End Function
    Function Xoa_Phieu_Nhap(ma_co_so As String, ma_phieu As String) As OutResult
        Dim rs As New OutResult
        rs.Data = CreateJSon(String.Format("/api/lien_thong/phieu_nhap/{0}/{1}", ma_co_so, ma_phieu), "", _ToKen, "DELETE")
        rs.Value = getByKey("code", rs.Data)
        rs.Key = getByKey("code", rs.Data)
        rs.Msg = rs.Data
        Return rs
    End Function
#End Region
#Region "Tạo phiếu xuất"
    Function Them_Phieu_xuat(dt As Phieu_Xuat) As OutResult
        Dim rs As New OutResult
        rs.Data = CreateJSon("api/lien_thong/phieu_xuat", dt.ToJSon, _ToKen, "POST")
        rs.Value = getByKey("ma_phieu_xuat_quoc_gia", rs.Data)
        rs.Msg = rs.Data
        Return rs
    End Function
    Function Xoa_Phieu_xuat(ma_co_so As String, ma_phieu As String) As OutResult
        Dim rs As New OutResult
        rs.Data = CreateJSon(String.Format("api/lien_thong/phieu_xuat/{0}/{1}", ma_co_so, ma_phieu), "", _ToKen, "DELETE")
        rs.Value = getByKey("code", rs.Data)
        rs.Key = getByKey("code", rs.Data)
        rs.Msg = rs.Data
        Return rs
    End Function
#End Region
#Region "Xuất danh mục"
    Function Them_Danh_Muc(dt As ThuocInfor) As OutResult
        Dim rs As New OutResult
        rs.Data = CreateJSon("api/lien_thong/thuoc_co_so/them_thuoc", dt.ToJSon, _ToKen, "POST")
        rs.Value = rs.Data.Replace("""", "")
        rs.Msg = rs.Data
        Return rs
    End Function
    Function Sua_Danh_Muc(dt As ThuocInfor) As OutResult
        Dim rs As New OutResult
        rs.Data = CreateJSon("api/lien_thong/thuoc_co_so/cap_nhat_thuoc", dt.ToJSon, _ToKen, "PUT")
        rs.Value = rs.Data.Replace("""", "")
        rs.Msg = rs.Data
        Return rs
    End Function
    Function Xoa_Danh_Muc(ma_thuoc As String) As OutResult
        Dim rs As New OutResult
        rs.Data = CreateJSon(String.Format("api/lien_thong/thuoc_co_so/xoa_thuoc/{0}", ma_thuoc), "", _ToKen, "DELETE")
        rs.Value = getByKey("code", rs.Data)
        rs.Key = getByKey("code", rs.Data)
        rs.Msg = rs.Data
        Return rs
    End Function
#End Region
#Region "Sub support"
    Private Sub convert1Record(ByVal _s As String, ByRef _dt As DataTable)
        If _dt Is Nothing Then _dt = New DataTable
        Dim _dsFields() As String = _s.Replace("[", "").Replace("]", "").Split(New String() {",""", """", ":", "}", "{"}, StringSplitOptions.RemoveEmptyEntries)
        If _dsFields.Length < 2 Then Return
        _dt.Rows.Add(_dt.NewRow)
        For i2 = 0 To _dsFields.Length - 1 Step 2
            If i2 + 1 < _dsFields.Length Then
                If Not _dt.Columns.Contains(_dsFields(i2)) Then
                    _dt.Columns.Add(_dsFields(i2))
                End If
                _dt.Rows(_dt.Rows.Count - 1)(_dsFields(i2)) = _dsFields(i2 + 1)
            End If
        Next
    End Sub
    Private Function AsetContentJSon(ByVal ParamArray pr() As String) As String
        Dim St() As String = {}
        For i = 0 To pr.Length - 1 Step 2
            ReDim Preserve St(St.Length)
            St(UBound(St)) = """" & pr(i) & """:""" & pr(i + 1) & """"
        Next
        Return "{" & Join(St, ",") & "}"
    End Function
    Private Function MD5(ByVal chuoi_nguon As String) As String
        Dim ASCIIenc As New ASCIIEncoding
        Dim strReturn As String = ""
        Dim ByteSourceText() As Byte = ASCIIenc.GetBytes(chuoi_nguon)
        Dim Md5Hash As New MD5CryptoServiceProvider
        Dim ByteHash() As Byte = Md5Hash.ComputeHash(ByteSourceText)
        For Each b As Byte In ByteHash
            strReturn &= b.ToString("x2")
        Next
        Return strReturn
    End Function
    Private Function getByKey(ByVal key As String, ByVal val As String) As String
        Dim _ar As String() = val.Split(New String() {"""", ":", ",", "{", "}"}, StringSplitOptions.RemoveEmptyEntries)
        Return If(Array.IndexOf(_ar, key) >= 0, _ar(Array.IndexOf(_ar, key) + 1), "")
    End Function
    Private Function CreateJSon(ByVal Head As String, ByVal param As String, Optional tken As String = "", Optional Method As String = "POST") As Object
        Dim baseAddress As String = _Url & Head
        Dim http As HttpWebRequest = HttpWebRequest.Create(New Uri(baseAddress))
        If tken <> "" Then http.Headers.Add("Authorization", "bearer " & tken & "")
        http.ContentType = "application/json"
        http.MediaType = "application/json"
        http.Accept = "application/json"
        http.Method = Method
        IO.File.WriteAllLines("xuatlt.txt", New String() {param, _ToKen})
        If param <> "" Then
            Dim encoding As UTF8Encoding = New UTF8Encoding()
            Dim bytes() As Byte = encoding.GetBytes(param)
            Dim newStream As Stream = http.GetRequestStream()
            newStream.Write(bytes, 0, bytes.Length)
            newStream.Close()
        End If
        Try
            Dim response = http.GetResponse()
            Dim stream = response.GetResponseStream()
            Dim sr As New StreamReader(stream)
            Dim content As Object = sr.ReadToEnd()
            Return content
        Catch Ex As WebException
            IO.File.WriteAllText("er.txt", Ex.Message.ToString)
            Dim m As MemoryStream = Ex.Response.GetResponseStream()
            Dim b = New StreamReader(m)
            Dim _s As String = b.ReadToEnd
            Return _s
        End Try
    End Function
#End Region
#End Region
#Region "Kieu DL"
    Public Shared Function GetEnumDescription(ByVal EnumConstant As [Enum]) As String
        Dim attr() As DescriptionAttribute = DirectCast(EnumConstant.GetType().GetField(EnumConstant.ToString()).GetCustomAttributes(GetType(DescriptionAttribute), False), DescriptionAttribute())
        Return If(attr.Length > 0, attr(0).Description, EnumConstant.ToString)
    End Function
    Enum TrangThai
        Xem = 0
        Them = 1
        Sua = 2
        Xoa = 3
    End Enum
    Enum LoaiPhieu
        ''' <summary>
        ''' Đơn thuốc
        ''' </summary>
        ''' <remarks></remarks>
        <Description("Đơn thuốc")> Donthuoc = 0
        ''' <summary>
        ''' Hóa đơn bán
        ''' </summary>
        ''' <remarks></remarks>
        <Description("Hóa đơn bán")> Hoadon = 1
        ''' <summary>
        ''' Phiếu nhập
        ''' </summary>
        ''' <remarks></remarks>
        <Description("Phiếu nhập")> phieunhap = 2
        ''' <summary>
        ''' Phiếu xuất
        ''' </summary>
        ''' <remarks></remarks>
        <Description("Phiếu xuất")> phieuxuat = 3
    End Enum
    Class OutResult
        Public Key As String
        Public Msg As String
        Public Data As String
        Public Value As String
    End Class
#End Region
End Class
Public Class BaseItem
    Public Function ContentField(_name As String) As Boolean
        For Each fIn As FieldInfo In Me.GetType.GetFields
            If fIn.Name = _name Then Return True
        Next
        Return False
    End Function
End Class
Public Class DonThuocCoSo
    Public ma_don_thuoc_co_so_kcb As String
    Public Thong_Tin_Benh_Nhan As ThongTinBenhNhan
    Public Thong_Tin_Benh As Thongtinbenh
    Public thong_tin_don_vi As ThongTinCoSo
    Public thong_tin_don_thuoc() As Chitietdon = {}
    Public ngay_ke_don As String
    Public nguoi_ke_don As String
    Sub New(madonthuoccs As String)
        ma_don_thuoc_co_so_kcb = madonthuoccs
        Thong_Tin_Benh_Nhan = New ThongTinBenhNhan
        Thong_Tin_Benh = New Thongtinbenh
        thong_tin_don_vi = New ThongTinCoSo
    End Sub
    Sub ThemChiTiet(Optional ByVal mC As Integer = 0)
        ReDim Preserve thong_tin_don_thuoc(thong_tin_don_thuoc.Length)
        thong_tin_don_thuoc(UBound(thong_tin_don_thuoc)) = New Chitietdon("", "", "", "", "", "", "", 0)
    End Sub
    Function ToJSon() As String
        Return JsonConvert.SerializeObject(Me)
    End Function
    Class ThongTinBenhNhan
        Public ma_benh_nhan As String
        Public ho_ten As String
        Public tuoi As String
        Public gioi_tinh As String
        Public dia_chi As String
    End Class
    Class Thongtinbenh
        Public ma_benh As String
        Public ten_benh As String
    End Class
    Class ThongTinCoSo
        Public ma_co_so_kcb As String
        Public ten_co_so_kcb As String
    End Class
    Class Chitietdon
        Public ma_thuoc As String
        Public ten_thuoc As String
        Public don_vi_tinh As String
        Public ham_luong As String
        Public duong_dung As String
        Public lieu_dung As String
        Public so_dang_ky As String
        Public so_luong As String
        Sub New()

        End Sub
        Sub New(mathuoc As String, tenthuoc As String, dongvitinh As String, hamluong As String, duongdung As String, lieudung As String, sodk As String, soluong As Double)
            Me.ma_thuoc = mathuoc
            Me.ten_thuoc = tenthuoc
            Me.don_vi_tinh = dongvitinh
            Me.ham_luong = hamluong
            Me.lieu_dung = lieudung
            Me.so_dang_ky = sodk
            Me.so_luong = soluong
        End Sub
    End Class
End Class
Public Class Hoa_Don
    Public ma_hoa_don As String
    Public ma_co_so As String
    Public ma_don_thuoc_quoc_gia As String
    Public ngay_ban As String
    Public ho_ten_nguoi_ban As String
    Public ho_ten_khach_hang As String
    Public hoa_don_chi_tiet() As Thong_tin_thuoc = {}
    Sub Them_Chi_Tiet(mathuoc As String, tenthuoc As String, solo As String, ngaysanxuat As String, handung As String, donvitinh As String, hamluong As String, _
         duongdung As String, lieudung As String, sodangky As String, soluong As String, dongia As String, thanhtien As String, tylequydoi As String)
        ReDim Preserve hoa_don_chi_tiet(hoa_don_chi_tiet.Length)
        hoa_don_chi_tiet(UBound(hoa_don_chi_tiet)) = New Thong_tin_thuoc
        hoa_don_chi_tiet(UBound(hoa_don_chi_tiet)).ma_thuoc = mathuoc
        hoa_don_chi_tiet(UBound(hoa_don_chi_tiet)).ten_thuoc = tenthuoc
        hoa_don_chi_tiet(UBound(hoa_don_chi_tiet)).so_lo = solo
        hoa_don_chi_tiet(UBound(hoa_don_chi_tiet)).ngay_san_xuat = ngaysanxuat
        hoa_don_chi_tiet(UBound(hoa_don_chi_tiet)).han_dung = handung
        hoa_don_chi_tiet(UBound(hoa_don_chi_tiet)).don_vi_tinh = donvitinh
        hoa_don_chi_tiet(UBound(hoa_don_chi_tiet)).ham_luong = hamluong
        hoa_don_chi_tiet(UBound(hoa_don_chi_tiet)).duong_dung = duongdung
        hoa_don_chi_tiet(UBound(hoa_don_chi_tiet)).lieu_dung = lieudung
        hoa_don_chi_tiet(UBound(hoa_don_chi_tiet)).so_dang_ky = sodangky
        hoa_don_chi_tiet(UBound(hoa_don_chi_tiet)).so_luong = soluong
        hoa_don_chi_tiet(UBound(hoa_don_chi_tiet)).don_gia = dongia
        hoa_don_chi_tiet(UBound(hoa_don_chi_tiet)).thanh_tien = thanhtien
        hoa_don_chi_tiet(UBound(hoa_don_chi_tiet)).ty_le_quy_doi = tylequydoi
    End Sub
    Function ToJSon() As String
        Return JsonConvert.SerializeObject(Me)
    End Function
    Class Thong_tin_thuoc
        Inherits BaseItem
        Public ma_thuoc As String
        Public ten_thuoc As String
        Public so_lo As String
        Public ngay_san_xuat As String
        Public han_dung As String
        Public don_vi_tinh As String
        Public ham_luong As String
        Public duong_dung As String
        Public lieu_dung As String
        Public so_dang_ky As String
        Public so_luong As String
        Public don_gia As String
        Public thanh_tien As String
        Public ty_le_quy_doi As String
    End Class
End Class
Public Class Phieu_Nhap
    Public ma_phieu As String
    Public ma_co_so As String
    Public ngay_nhap As String
    Public loai_phieu_nhap As String
    Public ghi_chu As String
    Public ten_co_so_cung_cap As String
    Public chi_tiet() As Chitiet = {}
    Sub ThemChiTiet()
        ReDim Preserve chi_tiet(chi_tiet.Length)
        chi_tiet(UBound(chi_tiet)) = New Chitiet
    End Sub
    Sub ThemChiTiet(mathuoc As String, tenthuoc As String, solo As String, ngaysanxuat As String, handung As String, sodklh As String, soluong As String, dongia As String, donvitinh As String)
        ReDim Preserve chi_tiet(chi_tiet.Length)
        chi_tiet(UBound(chi_tiet)) = New Chitiet
        chi_tiet(UBound(chi_tiet)).ma_thuoc = mathuoc
        chi_tiet(UBound(chi_tiet)).ten_thuoc = tenthuoc
        chi_tiet(UBound(chi_tiet)).so_lo = solo
        chi_tiet(UBound(chi_tiet)).ngay_san_xuat = ngaysanxuat
        chi_tiet(UBound(chi_tiet)).han_dung = handung
        chi_tiet(UBound(chi_tiet)).so_dklh = sodklh
        chi_tiet(UBound(chi_tiet)).so_luong = soluong
        chi_tiet(UBound(chi_tiet)).don_gia = dongia
        chi_tiet(UBound(chi_tiet)).don_vi_tinh = donvitinh
    End Sub
    Function ToJSon() As String
        Return JsonConvert.SerializeObject(Me)
    End Function
    Class Chitiet
        Public ma_thuoc As String
        Public ten_thuoc As String
        Public so_lo As String
        Public ngay_san_xuat As String
        Public han_dung As String
        Public so_dklh As String
        Public so_luong As String
        Public don_gia As String
        Public don_vi_tinh As String
    End Class
End Class
Public Class Phieu_Xuat
    Public ma_phieu As String
    Public ma_co_so As String
    Public ngay_xuat As String
    Public loai_phieu_xuat As String
    Public ghi_chu As String
    Public ten_co_so_nhan As String
    Public chi_tiet() As Chitiet = {}
    Sub ThemChiTiet(mathuoc As String, tenthuoc As String, solo As String, ngaysanxuat As String, handung As String, sodklh As String, soluong As String, dongia As String, donvitinh As String)
        ReDim Preserve chi_tiet(chi_tiet.Length)
        chi_tiet(UBound(chi_tiet)) = New Chitiet
        chi_tiet(UBound(chi_tiet)).ma_thuoc = mathuoc
        chi_tiet(UBound(chi_tiet)).ten_thuoc = tenthuoc
        chi_tiet(UBound(chi_tiet)).so_lo = solo
        chi_tiet(UBound(chi_tiet)).ngay_san_xuat = ngaysanxuat
        chi_tiet(UBound(chi_tiet)).han_dung = handung
        chi_tiet(UBound(chi_tiet)).so_dklh = sodklh
        chi_tiet(UBound(chi_tiet)).so_luong = soluong
        chi_tiet(UBound(chi_tiet)).don_gia = dongia
        chi_tiet(UBound(chi_tiet)).don_vi_tinh = donvitinh
    End Sub
    Sub ThemChiTiet()
        ReDim Preserve chi_tiet(chi_tiet.Length)
        chi_tiet(UBound(chi_tiet)) = New Chitiet
    End Sub
    Function ToJSon() As String
        Return JsonConvert.SerializeObject(Me)
    End Function
    Class Chitiet
        Public ma_thuoc As String
        Public ten_thuoc As String
        Public so_lo As String
        Public ngay_san_xuat As String
        Public han_dung As String
        Public so_dklh As String
        Public so_luong As String
        Public don_gia As String
        Public don_vi_tinh As String
    End Class
End Class
Public Class ThuocInfor
    Public ma_co_so As String
    Public ma_thuoc As String
    Public ten_thuoc As String
    Public so_dang_ky As String
    Public ten_hoat_chat As String
    Public ham_luong As String
    Public dong_goi As String
    Public hang_san_xuat As String
    Public nuoc_san_xuat As String
    Public don_vi_tinh As String
    Public Function ToJSon() As String
        Return JsonConvert.SerializeObject(Me)
    End Function
End Class


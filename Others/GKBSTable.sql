/****** Object:  Table [dbo].[aSampImgstore]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[aSampImgstore](
	[ImgData] [varbinary](max) NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblAccountType]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblAccountType](
	[TypeId] [int] IDENTITY(1,1) NOT NULL,
	[TypeName] [nvarchar](255) NOT NULL,
	[Active] [int] NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_AccTypeID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_AccTypeID] ON [dbo].[tblAccountType]
(
	[TypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblAppConfig]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblAppConfig](
	[AppId] [int] IDENTITY(1,1) NOT NULL,
	[AppName] [nvarchar](50) NOT NULL,
	[AppValue] [nvarchar](max) NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Index [IX_AppConfigID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_AppConfigID] ON [dbo].[tblAppConfig]
(
	[AppId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblAppPasswordSettings]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblAppPasswordSettings](
	[PwdID] [int] IDENTITY(1,1) NOT NULL,
	[Particulars] [nvarchar](255) NULL,
	[Password] [nvarchar](max) NULL,
	[Active] [int] NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Index [IX_AppPwdSettID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_AppPwdSettID] ON [dbo].[tblAppPasswordSettings]
(
	[PwdID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblAuditLogin]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblAuditLogin](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[DeviceName] [nvarchar](255) NULL,
	[UserID] [int] NULL,
	[LoginTime] [datetime] NULL,
	[LogoutTime] [datetime] NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblAutomaticIndent]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblAutomaticIndent](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ProductCode] [nvarchar](255) NULL,
	[ProductName] [nvarchar](255) NULL,
	[EAN] [nvarchar](255) NULL,
	[UDCode] [nvarchar](255) NULL,
	[UDName] [nvarchar](255) NULL,
	[PurchasePrice] [decimal](25, 6) NULL,
	[Qty] [decimal](25, 6) NULL,
	[BaseUom] [nvarchar](255) NULL,
	[RequiredStock] [nvarchar](255) NULL,
	[AutomaticIndent] [nvarchar](255) NULL,
	[cBy] [nvarchar](255) NULL,
	[cDate] [date] NULL,
	[mBy] [nvarchar](255) NULL,
	[mDate] [date] NULL,
	[VendorName] [nvarchar](255) NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblBackDateTran]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblBackDateTran](
	[DocPrefix] [int] NULL,
	[Docvalue] [int] NULL,
	[TranCreationDate] [date] NULL,
	[TranDate] [date] NULL,
	[OrgId] [int] NULL,
	[RefId] [int] NULL,
	[Status] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblBarcodePrintDetails]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblBarcodePrintDetails](
	[BarID] [int] IDENTITY(1,1) NOT NULL,
	[PrintID] [int] NULL,
	[ConfigName] [nvarchar](255) NULL,
	[Title] [nvarchar](255) NULL,
	[PrinterName] [nvarchar](255) NULL,
	[PathName] [nvarchar](255) NULL,
	[FileName] [nvarchar](255) NULL,
	[Width] [int] NULL,
	[Height] [int] NULL,
	[NoofRows] [int] NULL,
	[Label1] [nvarchar](255) NULL,
	[Label2] [nvarchar](255) NULL,
	[Label3] [nvarchar](255) NULL,
	[Active] [int] NULL,
	[Cby] [int] NULL,
	[CDate] [datetime] NULL,
	[Mby] [int] NULL,
	[MDATE] [datetime] NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblBarcodePrinterConfig]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblBarcodePrinterConfig](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[MachineName] [nvarchar](255) NULL,
	[MotherBoardSno] [nvarchar](255) NULL,
	[PrinterName] [nvarchar](255) NULL,
	[ConfigID] [int] NULL,
	[DefaultConfig] [int] NULL,
	[PrintYN] [int] NULL,
	[ConfigName] [nvarchar](255) NULL,
	[Title] [nvarchar](255) NULL,
	[FileLocation] [nvarchar](255) NULL,
	[Filename] [nvarchar](255) NULL,
	[Height] [int] NULL,
	[Width] [int] NULL,
	[RowCounts] [int] NULL,
	[Label1] [nvarchar](255) NULL,
	[Label2] [nvarchar](255) NULL,
	[Label3] [nvarchar](255) NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblBranchOffice]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblBranchOffice](
	[BranchID] [int] IDENTITY(1,1) NOT NULL,
	[BranchCode] [nvarchar](255) NOT NULL,
	[BranchName] [nvarchar](255) NOT NULL,
	[BranchAdd] [nvarchar](255) NULL,
	[ContPerson] [nvarchar](255) NULL,
	[MobNO] [nvarchar](255) NULL,
	[StateId] [int] NULL,
	[IfRegister] [int] NULL,
	[GSTIN] [nvarchar](255) NULL,
	[Active] [int] NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
	[BranchAdd2] [nvarchar](255) NULL,
	[BranchAdd3] [nvarchar](255) NULL,
	[MastAPILink] [nvarchar](max) NULL,
	[StockAPILink] [nvarchar](max) NULL,
	[AccountID] [int] NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Index [IX_BranchID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_BranchID] ON [dbo].[tblBranchOffice]
(
	[BranchID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblClosingStock]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblClosingStock](
	[ClsId] [int] IDENTITY(1,1) NOT NULL,
	[ClsDate] [date] NULL,
	[ProdId] [smallint] NULL,
	[BatchNo] [nvarchar](255) NULL,
	[PKD] [date] NULL,
	[Expiry] [date] NULL,
	[SaleQty] [decimal](25, 6) NULL,
	[FreeQty] [decimal](25, 6) NULL,
	[DmgQty] [decimal](25, 6) NULL,
	[PurchPrice] [decimal](25, 6) NULL,
	[SaleStockValue] [decimal](25, 6) NULL,
	[DmgStockValue] [decimal](25, 6) NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_ClsStk]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_ClsStk] ON [dbo].[tblClosingStock]
(
	[ClsDate] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblCollPMDetails]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblCollPMDetails](
	[ColID] [int] NOT NULL,
	[CollAmt] [decimal](25, 6) NOT NULL,
	[AccId] [int] NOT NULL,
	[PaymentTermID] [int] NOT NULL,
	[Cheque/DD Number] [nvarchar](50) NULL,
	[BankAccID] [int] NULL,
	[NeftID] [nvarchar](50) NULL,
	[Date] [date] NULL,
	[PayAt] [nvarchar](255) NULL,
	[IfscCode] [nvarchar](11) NULL,
	[BankName] [nvarchar](255) NULL,
	[BranchName] [nvarchar](255) NULL,
	[AmtRecd] [decimal](25, 6) NOT NULL,
	[Status] [int] NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_CollPMID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_CollPMID] ON [dbo].[tblCollPMDetails]
(
	[ColID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblColorSettings]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblColorSettings](
	[ThemeID] [int] NULL,
	[ThemeName] [nvarchar](255) NULL,
	[AppId] [int] NULL,
	[AppName] [nvarchar](255) NULL,
	[AppValue] [nvarchar](255) NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_ThemeID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_ThemeID] ON [dbo].[tblColorSettings]
(
	[ThemeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblComAccountType]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblComAccountType](
	[ID] [smallint] NULL,
	[Name] [nvarchar](max) NULL,
	[MastTypeID] [smallint] NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblCompanyRegistration]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblCompanyRegistration](
	[CompanyId] [int] IDENTITY(1,1) NOT NULL,
	[CompanyCode] [nvarchar](255) NULL,
	[CompanyName] [nvarchar](255) NULL,
	[RegisterKey] [nvarchar](255) NULL,
	[bl_Address] [nvarchar](255) NULL,
	[bl_Country] [nvarchar](255) NULL,
	[bl_State] [nvarchar](255) NULL,
	[bl_City] [nvarchar](255) NULL,
	[bl_PIN] [nvarchar](255) NULL,
	[bl_Zip] [nvarchar](255) NULL,
	[sh_Address] [nvarchar](255) NULL,
	[sh_Country] [nvarchar](255) NULL,
	[sh_State] [nvarchar](255) NULL,
	[sh_City] [nvarchar](255) NULL,
	[sh_PIN] [nvarchar](255) NULL,
	[sh_Zip] [nvarchar](255) NULL,
	[Mobile] [nvarchar](255) NULL,
	[phone] [nvarchar](255) NULL,
	[fax] [nvarchar](255) NULL,
	[web] [nvarchar](255) NULL,
	[email] [nvarchar](255) NULL,
	[Contact_Person] [nvarchar](255) NULL,
	[TNGST] [nvarchar](255) NULL,
	[EAN] [nvarchar](255) NULL,
	[FSSAI] [nvarchar](255) NULL,
	[CST] [nvarchar](255) NULL,
	[CST Date] [date] NULL,
	[Dl_20] [nvarchar](255) NULL,
	[Dl_21] [nvarchar](255) NULL,
	[FinancialStartDate] [nvarchar](255) NULL,
	[OperationStartDate] [nvarchar](255) NULL,
	[RegisteredDate] [date] NULL,
	[Column6] [nvarchar](255) NULL,
	[Column1] [nvarchar](255) NULL,
	[Column2] [nvarchar](255) NULL,
	[Column3] [nvarchar](255) NULL,
	[Column4] [nvarchar](255) NULL,
	[Column5] [nvarchar](255) NULL,
	[Remark1] [nvarchar](255) NULL,
	[Remark2] [nvarchar](255) NULL,
	[AppPath] [nvarchar](max) NULL,
	[LastBackUpDate] [date] NULL,
	[StockClosingFlag] [int] NULL,
	[StockClosingDate] [date] NULL,
	[DEP_Date] [date] NULL,
	[AadharNo] [nvarchar](20) NULL,
	[StateID] [int] NULL,
	[IfRegister] [int] NULL,
	[GSTIN] [nvarchar](20) NULL,
	[F_SD] [date] NULL,
	[F_ED] [date] NULL,
	[CopyPath] [nvarchar](255) NULL,
	[exedate] [int] NULL,
	[WebExpiryDate] [date] NULL,
	[ShirnkDate] [date] NULL,
	[UpdateClsDate] [date] NULL,
	[NewEXEDate] [int] NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblContraMode]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblContraMode](
	[ModeId] [int] NULL,
	[ModeName] [nvarchar](255) NOT NULL,
	[Status] [int] NULL,
 CONSTRAINT [PK_tblContraMode] PRIMARY KEY NONCLUSTERED 
(
	[ModeName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblContraType]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblContraType](
	[TypeId] [int] NULL,
	[TypeName] [nvarchar](255) NOT NULL,
	[Status] [int] NULL,
 CONSTRAINT [PK_tblContraType] PRIMARY KEY NONCLUSTERED 
(
	[TypeName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblConvertionType]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblConvertionType](
	[ConvertionTypeId] [int] IDENTITY(1,1) NOT NULL,
	[ConvertionType] [nvarchar](255) NULL,
	[Active] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_ConvertionTypeID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_ConvertionTypeID] ON [dbo].[tblConvertionType]
(
	[ConvertionTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblCustBeatAndSalesman]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblCustBeatAndSalesman](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[CustomerId] [int] NULL,
	[BeatId] [int] NULL,
	[SalesmanId] [int] NULL,
	[CustomerOrderByBeat] [int] NULL,
	[CDate] [datetime] NULL,
	[MDate] [date] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_CustBeatAndSalesmanID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_CustBeatAndSalesmanID] ON [dbo].[tblCustBeatAndSalesman]
(
	[CustomerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblCustHierarchyLevel]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblCustHierarchyLevel](
	[CustLevelId] [int] NOT NULL,
	[CustLevelName] [nvarchar](255) NOT NULL,
	[CBy] [int] NULL,
	[Cdate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
 CONSTRAINT [PK__tblcustH__9D88A68A3CBF0154] PRIMARY KEY NONCLUSTERED 
(
	[CustLevelName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_CustHierarchyLevelID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_CustHierarchyLevelID] ON [dbo].[tblCustHierarchyLevel]
(
	[CustLevelId] ASC,
	[CustLevelName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblCustHierarchylevelDefn]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblCustHierarchylevelDefn](
	[CustomerID] [int] IDENTITY(1,1) NOT NULL,
	[CustomerName] [nvarchar](255) NOT NULL,
	[CustomerParentID] [int] NULL,
	[CustomerLevel] [int] NULL,
	[CBy] [int] NULL,
	[Cdate] [datetime] NULL,
	[MDate] [datetime] NULL,
	[MBy] [int] NULL,
 CONSTRAINT [PK_tblCustHierarchylevelDefn] PRIMARY KEY NONCLUSTERED 
(
	[CustomerName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_CustHierarchylevelDefnID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_CustHierarchylevelDefnID] ON [dbo].[tblCustHierarchylevelDefn]
(
	[CustomerID] ASC,
	[CustomerName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblCustomerStockRequest]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblCustomerStockRequest](
	[IdnID] [int] IDENTITY(1,1) NOT NULL,
	[Date] [date] NULL,
	[ProdID] [int] NULL,
	[Qty] [decimal](25, 6) NULL,
	[Price] [decimal](25, 6) NULL,
	[UOMID] [int] NULL,
	[CustName] [nvarchar](255) NULL,
	[MobileNo] [nvarchar](255) NULL,
	[CBy] [nvarchar](255) NULL,
	[CDate] [date] NULL,
	[Status] [int] NULL,
	[RequestDate] [date] NOT NULL,
	[Pname] [nvarchar](255) NULL,
	[Pcode] [nvarchar](255) NULL,
	[CustId] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_CustomerStockRequest]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_CustomerStockRequest] ON [dbo].[tblCustomerStockRequest]
(
	[IdnID] ASC,
	[ProdID] ASC,
	[Date] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblDataTypes]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblDataTypes](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[Type] [nvarchar](255) NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_DataTypesID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_DataTypesID] ON [dbo].[tblDataTypes]
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblDefaultAppConfig]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblDefaultAppConfig](
	[Appid] [int] NULL,
	[AppName] [nvarchar](255) NULL,
	[AppValue] [nvarchar](max) NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Index [IX_DefaultAppConfigID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_DefaultAppConfigID] ON [dbo].[tblDefaultAppConfig]
(
	[Appid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblDeliveryOrderDetail]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblDeliveryOrderDetail](
	[DODtlID] [int] IDENTITY(1,1) NOT NULL,
	[DOID] [int] NULL,
	[InvIdentID] [int] NULL,
	[Status] [int] NULL,
	[RtnBy] [int] NULL,
	[Rtndate] [datetime] NULL,
	[DelivBy] [int] NULL,
	[DelivTime] [datetime] NULL,
	[Latitude] [nvarchar](255) NULL,
	[Longtitude] [nvarchar](255) NULL,
	[ReceiverName] [nvarchar](255) NULL,
	[ReOpenBy] [int] NULL,
	[ReOpenDate] [datetime] NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblDeliveryOrderHeader]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblDeliveryOrderHeader](
	[DOID] [int] IDENTITY(1,1) NOT NULL,
	[DODate] [date] NULL,
	[DocID] [nvarchar](255) NULL,
	[DocPrefix] [int] NULL,
	[DocValue] [int] NULL,
	[VehicleID] [int] NULL,
	[Status] [int] NULL,
	[CBy] [int] NULL,
	[Cdate] [datetime] NULL,
	[UDFID] [int] NULL,
	[UDFDocID] [nvarchar](255) NULL,
	[UDFDocPrefix] [nvarchar](255) NULL,
	[UDFDocValue] [int] NULL,
	[BeatIDs] [nvarchar](255) NULL,
	[SalemanIDs] [nvarchar](255) NULL,
	[CustIDs] [nvarchar](255) NULL,
	[DocRange] [nvarchar](max) NULL,
	[InclDocRange] [tinyint] NULL,
	[FromDate] [date] NULL,
	[ToDate] [date] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Index [IX_tblDeliveryOrderHeader]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE UNIQUE CLUSTERED INDEX [IX_tblDeliveryOrderHeader] ON [dbo].[tblDeliveryOrderHeader]
(
	[DOID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblDetailforFinacialReport]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblDetailforFinacialReport](
	[ReportID] [int] NULL,
	[LevelID] [int] NULL,
	[FieldID] [int] NULL,
	[ColumnName] [nvarchar](255) NULL,
	[ParamType] [int] NULL,
	[IsAutoList] [nvarchar](255) NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_DetailforFinacialReportID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_DetailforFinacialReportID] ON [dbo].[tblDetailforFinacialReport]
(
	[ReportID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblDetailProcedureInfo]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblDetailProcedureInfo](
	[RiId] [int] NULL,
	[ProcId] [int] NULL,
	[HeaderFieldId] [int] NULL,
	[FooterColumnName] [nvarchar](50) NULL,
	[ParamType] [nvarchar](50) NULL,
	[ParamOrder] [int] NULL,
	[IsExport] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_DetailProcedureInfoID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_DetailProcedureInfoID] ON [dbo].[tblDetailProcedureInfo]
(
	[RiId] ASC,
	[ProcId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblDGVColumnWidthHeaderFormat]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblDGVColumnWidthHeaderFormat](
	[TransID] [int] NOT NULL,
	[DgvFrame] [int] NULL,
	[ColumnId] [int] NOT NULL,
	[ColumnWidth] [int] NULL,
	[IsHiden] [int] NULL,
	[ColumnName] [nvarchar](255) NULL,
	[GridHidden] [int] NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_DGVColumnWidthHeaderFormatID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_DGVColumnWidthHeaderFormatID] ON [dbo].[tblDGVColumnWidthHeaderFormat]
(
	[TransID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblFAAccount]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblFAAccount](
	[AccountId] [int] IDENTITY(1,1) NOT NULL,
	[AccountName] [nvarchar](255) NOT NULL,
	[AccountGroup] [int] NOT NULL,
	[OpeningBalance] [decimal](25, 6) NULL,
	[FAType] [int] NOT NULL,
	[Active] [int] NOT NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
	[UserAccount] [int] NOT NULL,
	[SACCode] [nvarchar](250) NULL,
	[PANNumber] [nvarchar](20) NULL,
 CONSTRAINT [PK_tblFAAccount] PRIMARY KEY NONCLUSTERED 
(
	[AccountName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Index [IX_FAAccandGrpID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_FAAccandGrpID] ON [dbo].[tblFAAccount]
(
	[AccountId] ASC,
	[AccountGroup] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblFAGroup]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblFAGroup](
	[AccountGroupId] [int] IDENTITY(1,1) NOT NULL,
	[AccountGroupName] [nvarchar](250) NOT NULL,
	[ParentGroup] [int] NULL,
	[AccountType] [int] NULL,
	[Active] [int] NOT NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
	[UserGroup] [int] NULL,
	[LevelID] [smallint] NULL,
 CONSTRAINT [PK_tblFaAccountGroup] PRIMARY KEY NONCLUSTERED 
(
	[AccountGroupName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_FAGroupID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_FAGroupID] ON [dbo].[tblFAGroup]
(
	[AccountGroupId] ASC,
	[AccountGroupName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblFAJournal]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblFAJournal](
	[NoteID] [int] IDENTITY(1,1) NOT NULL,
	[DocID] [nvarchar](50) NOT NULL,
	[DocPrefix] [int] NULL,
	[DocValue] [int] NOT NULL,
	[DocDate] [date] NOT NULL,
	[DocRef] [nvarchar](255) NULL,
	[AccountID] [int] NOT NULL,
	[Credit] [decimal](25, 6) NOT NULL,
	[Debit] [decimal](25, 6) NOT NULL,
	[Balance] [decimal](25, 6) NULL,
	[Remarks] [nvarchar](255) NULL,
	[Narration] [nvarchar](255) NULL,
	[Status] [int] NULL,
	[Adjusment] [int] NOT NULL,
	[UDFId] [int] NULL,
	[UDFDocId] [nvarchar](255) NULL,
	[UDFDocPrefix] [nvarchar](255) NULL,
	[UDFDocValue] [int] NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
	[ClBy] [int] NULL,
	[ClDate] [datetime] NULL,
	[ChequeInfo] [nvarchar](255) NULL,
	[TransId] [int] NULL,
	[BRSDate] [date] NULL,
	[JVID] [int] NULL,
	[TransType] [nvarchar](255) NULL,
	[AdjValue] [decimal](25, 6) NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_FAJournalID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_FAJournalID] ON [dbo].[tblFAJournal]
(
	[AccountID] ASC,
	[DocDate] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblFAJournelCancel]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblFAJournelCancel](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[JVID] [int] NULL,
	[Adjustment] [decimal](25, 6) NULL,
	[AccountID] [int] NULL,
	[Status] [int] NULL,
	[NoteID] [int] NULL,
	[TransTpe] [nvarchar](255) NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_FAJournelCancelAccID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_FAJournelCancelAccID] ON [dbo].[tblFAJournelCancel]
(
	[AccountID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblFAType]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblFAType](
	[FAId] [int] NOT NULL,
	[FAType] [nvarchar](255) NOT NULL,
	[Active] [int] NOT NULL,
 CONSTRAINT [PK_tblFAType] PRIMARY KEY NONCLUSTERED 
(
	[FAType] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblFinacialParamInfo]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblFinacialParamInfo](
	[ParamID] [int] NULL,
	[ReportID] [int] NULL,
	[ParamName] [nvarchar](255) NULL,
	[ParamDataType] [nvarchar](255) NULL,
	[ParamDefaultValue] [nvarchar](255) NULL,
	[IsMandatory] [int] NULL,
	[Visible] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_tblFinacialParamInfo]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_tblFinacialParamInfo] ON [dbo].[tblFinacialParamInfo]
(
	[ParamID] ASC,
	[ReportID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblFinancialParameterInfo]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblFinancialParameterInfo](
	[ParamID] [int] IDENTITY(1,1) NOT NULL,
	[ReportID] [int] NOT NULL,
	[ParamName] [int] NULL,
	[ParamDataType] [nvarchar](50) NULL,
	[ParamDefaultValue] [nvarchar](50) NULL,
	[IsMandatory] [int] NOT NULL,
	[Visible] [int] NOT NULL,
 CONSTRAINT [PK_tblFinancialParameterInfo] PRIMARY KEY NONCLUSTERED 
(
	[ParamID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblFinancialParamName]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblFinancialParamName](
	[ParamID] [int] NOT NULL,
	[ParameterName] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_tblFinancialParamName] PRIMARY KEY NONCLUSTERED 
(
	[ParamID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblFinancialProcInfo]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblFinancialProcInfo](
	[ProcedureId] [int] NOT NULL,
	[ReportId] [int] NOT NULL,
	[ReportName] [nvarchar](255) NOT NULL,
	[ProcedureName] [nvarchar](255) NOT NULL,
	[ProcedureOrder] [int] NOT NULL,
	[ColumnAdd] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_FinancialProcInfoID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_FinancialProcInfoID] ON [dbo].[tblFinancialProcInfo]
(
	[ProcedureId] ASC,
	[ReportId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblFinancialProcParam]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblFinancialProcParam](
	[ProcedureID] [int] NOT NULL,
	[ParamID] [int] NOT NULL,
	[ParamOrder] [int] NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblFinancialReport]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblFinancialReport](
	[ReportId] [int] IDENTITY(1,1) NOT NULL,
	[ReportName] [nvarchar](255) NOT NULL,
	[ParentId] [int] NOT NULL,
	[Active] [int] NULL,
	[MenuID] [int] NULL,
 CONSTRAINT [PK_tblFinancialReport] PRIMARY KEY NONCLUSTERED 
(
	[ReportName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Index [IX_FinancialReportID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_FinancialReportID] ON [dbo].[tblFinancialReport]
(
	[ReportId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblFincialColumnInfo]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblFincialColumnInfo](
	[ReportID] [int] NULL,
	[LevelID] [int] NULL,
	[ColumnID] [int] NULL,
	[ColumnWidth] [int] NULL,
	[Hidden] [int] NULL,
	[DataType] [int] NULL,
	[Total] [int] NULL,
	[ColumnName] [nvarchar](255) NULL,
	[AlignMent] [int] NULL,
	[IsHParam] [int] NULL,
	[IsPrint] [tinyint] NULL,
	[PrintWidth] [int] NULL,
	[IsValidColumn] [tinyint] NULL,
	[PrintColName] [nvarchar](max) NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Index [IX_FincialColumnInfoID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_FincialColumnInfoID] ON [dbo].[tblFincialColumnInfo]
(
	[ReportID] ASC,
	[LevelID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblFinReportPrintConfigHeader]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblFinReportPrintConfigHeader](
	[ReportID] [int] NULL,
	[PrintMode] [int] NULL,
	[PaperType] [nvarchar](255) NULL,
	[PaperSizeType] [nvarchar](255) NULL,
	[Width] [decimal](25, 6) NULL,
	[Height] [decimal](25, 6) NULL,
	[ContinuesPaper] [int] NULL,
	[ItemPerPage] [int] NULL,
	[LineFeed] [int] NULL,
	[IncludeCut] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_ReportPrintConfigHeader]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_ReportPrintConfigHeader] ON [dbo].[tblFinReportPrintConfigHeader]
(
	[ReportID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblGeoHierarchyLevel]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblGeoHierarchyLevel](
	[GeoLevelId] [int] NOT NULL,
	[GeoLevelName] [nvarchar](255) NOT NULL,
	[CBy] [int] NULL,
	[Cdate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
 CONSTRAINT [PK__tblgeoHi__99938B27436BFEE3] PRIMARY KEY NONCLUSTERED 
(
	[GeoLevelName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblGeoHierarchylevelDefn]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblGeoHierarchylevelDefn](
	[GeoID] [int] IDENTITY(1,1) NOT NULL,
	[GeoName] [nvarchar](255) NOT NULL,
	[GeoParentID] [int] NOT NULL,
	[GeoLevel] [int] NOT NULL,
	[CBy] [int] NULL,
	[Cdate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
 CONSTRAINT [PK_tblGeoHierarchylevelDefn] PRIMARY KEY NONCLUSTERED 
(
	[GeoName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_GeoHierarchylevelDefnID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_GeoHierarchylevelDefnID] ON [dbo].[tblGeoHierarchylevelDefn]
(
	[GeoID] ASC,
	[GeoName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblGSTStateNameandCode]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblGSTStateNameandCode](
	[GST_State_ID] [int] IDENTITY(1,1) NOT NULL,
	[GST_State_Name] [nvarchar](255) NULL,
	[GST_State_Code] [nvarchar](10) NULL,
	[GST_TIN_No] [nvarchar](10) NULL,
	[Active] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_GSTStateNameandCodeID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_GSTStateNameandCodeID] ON [dbo].[tblGSTStateNameandCode]
(
	[GST_State_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblGSTType]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblGSTType](
	[TaxTypeID] [int] NULL,
	[GSTTypeName] [nvarchar](255) NULL,
	[GSTTypeID] [int] NULL,
	[Active] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_GSTTypeID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_GSTTypeID] ON [dbo].[tblGSTType]
(
	[TaxTypeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblInventoryDetail]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblInventoryDetail](
	[InventoryID] [int] NOT NULL,
	[ProdID] [int] NOT NULL,
	[NewBatchID] [int] NULL,
	[UpdatedBatchID] [int] NULL,
	[OrgPurPrice] [decimal](25, 6) NULL,
	[OrgQty] [decimal](25, 6) NULL,
	[OrgFreeQty] [decimal](25, 6) NULL,
	[OrgDmgQty] [decimal](25, 6) NULL,
	[OrgSalePrice] [decimal](25, 6) NULL,
	[OrgSaleQty] [decimal](25, 6) NULL,
	[ActualPurPrice] [decimal](25, 6) NULL,
	[ActualQty] [decimal](25, 6) NULL,
	[ActualFreeQty] [decimal](25, 6) NULL,
	[ActualDmgQty] [decimal](25, 6) NULL,
	[GrossAmt] [decimal](25, 6) NOT NULL,
	[AdjType] [int] NULL,
	[ReasonId] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_InventoryDetailID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_InventoryDetailID] ON [dbo].[tblInventoryDetail]
(
	[InventoryID] ASC,
	[ProdID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblInventoryHeader]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblInventoryHeader](
	[InventoryID] [int] IDENTITY(1,1) NOT NULL,
	[InventoryDate] [date] NOT NULL,
	[DocID] [nchar](10) NULL,
	[DocPrefix] [int] NOT NULL,
	[DocValue] [nvarchar](50) NOT NULL,
	[InventoryType] [int] NOT NULL,
	[TotalAmt] [decimal](25, 6) NOT NULL,
	[Status] [int] NOT NULL,
	[UDFId] [int] NULL,
	[UDFDocId] [nvarchar](255) NULL,
	[UDFDocPrefix] [nvarchar](255) NULL,
	[UDFDocValue] [int] NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
	[ConvertionTypeId] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_InventoryHeaderID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_InventoryHeaderID] ON [dbo].[tblInventoryHeader]
(
	[InventoryID] ASC,
	[InventoryDate] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblLoadChart]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblLoadChart](
	[ChartId] [int] NULL,
	[ChartName] [nvarchar](255) NULL,
	[Active] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMachineName]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMachineName](
	[Mid] [int] IDENTITY(1,1) NOT NULL,
	[Column1] [nvarchar](255) NULL,
	[Column2] [nvarchar](255) NULL,
	[CDate] [date] NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMailAddress]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMailAddress](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[MailHolderName] [nvarchar](255) NULL,
	[EmailID] [nvarchar](255) NULL,
	[Active] [int] NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_MailAddress]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_MailAddress] ON [dbo].[tblMailAddress]
(
	[ID] ASC,
	[EmailID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblManageRole]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblManageRole](
	[RoleId] [int] IDENTITY(1,1) NOT NULL,
	[RoleName] [nvarchar](50) NOT NULL,
	[Active] [int] NOT NULL,
	[CDate] [datetime] NULL,
	[MDate] [datetime] NULL,
	[CBy] [int] NULL,
	[MBy] [int] NULL,
 CONSTRAINT [PK_tblManageRole] PRIMARY KEY NONCLUSTERED 
(
	[RoleName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblManageUsers]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblManageUsers](
	[userid] [int] IDENTITY(1,1) NOT NULL,
	[username] [nvarchar](255) NOT NULL,
	[Mobilenumber] [nvarchar](255) NULL,
	[password] [nvarchar](255) NULL,
	[SecretQuestion] [int] NULL,
	[SecretAns] [nvarchar](255) NULL,
	[RoleId] [int] NULL,
	[Active] [int] NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
	[LoginID] [int] NULL,
	[LoginToken] [int] NULL,
	[TokenExpTime] [datetime] NULL,
	[EMailID] [nvarchar](255) NULL,
	[PwdResetCount] [smallint] NULL,
	[PwdResetTime] [datetime] NULL,
	[LPin] [nvarchar](255) NULL,
 CONSTRAINT [S_MUserID] PRIMARY KEY CLUSTERED 
(
	[userid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMapRole]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMapRole](
	[MapId] [int] IDENTITY(1,1) NOT NULL,
	[RoleId] [int] NOT NULL,
	[PermissionFormId] [int] NULL,
	[MenuPermission] [int] NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_MapRole]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_MapRole] ON [dbo].[tblMapRole]
(
	[RoleId] ASC,
	[MenuPermission] ASC,
	[PermissionFormId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastBank]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastBank](
	[BankId] [int] IDENTITY(1,1) NOT NULL,
	[BankName] [nvarchar](255) NOT NULL,
	[Active] [int] NOT NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
 CONSTRAINT [PK__tblmastB__DA9ADFAB4AB81AF0] PRIMARY KEY NONCLUSTERED 
(
	[BankName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastBankAccount]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastBankAccount](
	[BankACId] [int] IDENTITY(1,1) NOT NULL,
	[BankACNo] [nvarchar](255) NOT NULL,
	[BankACName] [nvarchar](255) NOT NULL,
	[Branchid] [int] NOT NULL,
	[ChequeBook] [int] NULL,
	[AccountTypeid] [int] NOT NULL,
	[ODLimit] [decimal](25, 6) NULL,
	[ODPersentage] [decimal](25, 6) NULL,
	[visamaster] [decimal](25, 6) NULL,
	[TaxTypeId] [int] NULL,
	[TaxId] [int] NULL,
	[Active] [int] NOT NULL,
	[AccountID] [int] NOT NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
	[SetDefault] [tinyint] NULL,
 CONSTRAINT [PK_tblMastBankAccount] PRIMARY KEY NONCLUSTERED 
(
	[BankACNo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblmastBankAccountType]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblmastBankAccountType](
	[TypeId] [int] IDENTITY(1,1) NOT NULL,
	[accountType] [nvarchar](255) NULL,
	[active] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastBankBranch]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastBankBranch](
	[Branchidentid] [int] IDENTITY(1,1) NOT NULL,
	[BranchName] [nvarchar](255) NOT NULL,
	[Ifsccode] [nvarchar](11) NULL,
	[Micrcode] [nvarchar](9) NULL,
	[Bankid] [int] NOT NULL,
	[Active] [int] NOT NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
 CONSTRAINT [PK__tblMastB__3903DB020880433F] PRIMARY KEY NONCLUSTERED 
(
	[BranchName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastBeat]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastBeat](
	[BeatId] [int] IDENTITY(1,1) NOT NULL,
	[BeatName] [nvarchar](255) NOT NULL,
	[GeoID] [int] NOT NULL,
	[GeoLevel] [int] NOT NULL,
	[Active] [int] NOT NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
	[TBeatName] [nvarchar](255) NULL,
 CONSTRAINT [PK_tblMastBeat] PRIMARY KEY NONCLUSTERED 
(
	[BeatName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Index [IX_MastBeatID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_MastBeatID] ON [dbo].[tblMastBeat]
(
	[BeatId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastBrand]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastBrand](
	[BrandID] [int] IDENTITY(1,1) NOT NULL,
	[BrandName] [nvarchar](255) NULL,
	[Active] [int] NULL,
	[cBy] [int] NULL,
	[cDate] [datetime] NULL,
	[mBy] [int] NULL,
	[mDate] [datetime] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_MastBrandID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_MastBrandID] ON [dbo].[tblMastBrand]
(
	[BrandID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastChequeBook]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastChequeBook](
	[ChequebookId] [int] IDENTITY(1,1) NOT NULL,
	[ChequeBookreferNo] [nvarchar](50) NOT NULL,
	[StartingChequeNo] [nvarchar](50) NOT NULL,
	[NoofLeaves] [int] NOT NULL,
	[BankACId] [int] NOT NULL,
	[Active] [int] NOT NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
 CONSTRAINT [PK__tblMastC__6586149266D536B1] PRIMARY KEY NONCLUSTERED 
(
	[ChequeBookreferNo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastChequeBookDetail]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastChequeBookDetail](
	[ChequebookId] [int] NOT NULL,
	[ChequeNo] [nvarchar](6) NOT NULL,
	[Status] [int] NOT NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_MastChequeBookDetailID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_MastChequeBookDetailID] ON [dbo].[tblMastChequeBookDetail]
(
	[ChequebookId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastCreditTerm]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastCreditTerm](
	[CreditId] [int] IDENTITY(1,1) NOT NULL,
	[CreditName] [nvarchar](255) NOT NULL,
	[CreditType] [int] NOT NULL,
	[CreditValue] [nvarchar](255) NULL,
	[Active] [int] NOT NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
 CONSTRAINT [PK__tblMastC__0987E7467C1A6C5A] PRIMARY KEY NONCLUSTERED 
(
	[CreditName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_MastCreditTermID]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_MastCreditTermID] ON [dbo].[tblMastCreditTerm]
(
	[CreditId] ASC,
	[CreditName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastCreditType]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastCreditType](
	[CreditTypeId] [int] IDENTITY(1,1) NOT NULL,
	[CreditName] [nvarchar](255) NULL,
	[Active] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastCustomer]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastCustomer](
	[CustId] [int] IDENTITY(1,1) NOT NULL,
	[CustCode] [nvarchar](255) NOT NULL,
	[CustName] [nvarchar](255) NOT NULL,
	[Hierarchy] [smallint] NULL,
	[CustomerTypeId] [tinyint] NULL,
	[Billadd1] [nvarchar](255) NULL,
	[Billadd2] [nvarchar](255) NULL,
	[Billadd3] [nvarchar](255) NULL,
	[Shipadd1] [nvarchar](255) NULL,
	[shipadd2] [nvarchar](255) NULL,
	[Shipadd3] [nvarchar](255) NULL,
	[ContactPerson] [nvarchar](255) NULL,
	[Ph1] [nvarchar](255) NULL,
	[Ph2] [nvarchar](255) NULL,
	[Mob1] [nvarchar](255) NULL,
	[Mob2] [nvarchar](255) NULL,
	[Email] [nvarchar](255) NULL,
	[Ownername] [nvarchar](255) NULL,
	[AUD] [int] NULL,
	[DIS] [decimal](25, 6) NULL,
	[Outvalue] [decimal](25, 6) NULL,
	[Overdueinv] [int] NULL,
	[CreditTermId] [int] NULL,
	[PaymentModeId] [int] NULL,
	[Tin] [nvarchar](255) NULL,
	[CST] [nvarchar](255) NULL,
	[CSTDate] [date] NULL,
	[PANNumber] [nvarchar](255) NULL,
	[Servtaxno] [nvarchar](255) NULL,
	[Fssino] [nvarchar](255) NULL,
	[TaxTypeId] [int] NOT NULL,
	[ApplicablepriceId] [int] NOT NULL,
	[AreaId] [int] NULL,
	[Pincode] [nvarchar](15) NULL,
	[Creditlimval] [decimal](25, 6) NULL,
	[Creditliminv] [int] NULL,
	[Credlimout] [decimal](25, 6) NULL,
	[Sysava] [int] NULL,
	[Remark] [nvarchar](255) NULL,
	[Active] [int] NOT NULL,
	[Cdate] [datetime] NULL,
	[Mdate] [datetime] NULL,
	[Cby] [int] NULL,
	[Mby] [int] NULL,
	[AccountID] [int] NOT NULL,
	[TrackPoint] [int] NULL,
	[ClosingTrackPoint] [decimal](25, 6) NULL,
	[AadharNo] [nvarchar](20) NULL,
	[StateID] [int] NULL,
	[IfRegister] [int] NULL,
	[GSTIN] [nvarchar](20) NULL,
	[OverducInvCount] [int] NULL,
	[TCustName] [nvarchar](255) NULL,
	[TBilladd1] [nvarchar](255) NULL,
	[TBilladd2] [nvarchar](255) NULL,
	[TBilladd3] [nvarchar](255) NULL,
	[TContPern] [nvarchar](255) NULL,
	[TCSTax] [bit] NOT NULL,
	[Latitude] [nvarchar](255) NULL,
	[Longtitude] [nvarchar](255) NULL,
	[Distance] [int] NULL,
 CONSTRAINT [PK_tblMastCustomer] PRIMARY KEY NONCLUSTERED 
(
	[CustId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [Code_tblMastCustomer] UNIQUE NONCLUSTERED 
(
	[CustCode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [Name_tblMastCustomer] UNIQUE NONCLUSTERED 
(
	[CustName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_MastCustomer]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_MastCustomer] ON [dbo].[tblMastCustomer]
(
	[CustId] ASC,
	[CustName] ASC,
	[AccountID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastCustomerType]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastCustomerType](
	[CustTypeId] [int] IDENTITY(1,1) NOT NULL,
	[CustType] [nvarchar](255) NOT NULL,
	[Active] [int] NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
 CONSTRAINT [PK_tblCustomerType_CustType] PRIMARY KEY NONCLUSTERED 
(
	[CustType] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_tblMastCustomerType]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_tblMastCustomerType] ON [dbo].[tblMastCustomerType]
(
	[CustTypeId] ASC,
	[CustType] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastDenomination]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastDenomination](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[DenominationName] [nvarchar](255) NULL,
	[Active] [int] NULL,
	[Cdate] [date] NULL,
	[Cby] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_MastDenomination]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_MastDenomination] ON [dbo].[tblMastDenomination]
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblmastdenominationPMDetails]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblmastdenominationPMDetails](
	[DId] [int] IDENTITY(1,1) NOT NULL,
	[DenoID] [int] NULL,
	[Denomination] [nvarchar](255) NULL,
	[DCount] [int] NULL,
	[Amount] [decimal](25, 6) NULL,
	[FormDocPrefix] [int] NULL,
	[TransID] [int] NULL,
	[Cdate] [date] NULL,
	[Cby] [int] NULL,
	[Status] [int] NULL,
	[SettlementCount] [int] NULL,
	[TransDate] [date] NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastDocSeries]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastDocSeries](
	[DocID] [int] NOT NULL,
	[TranName] [nvarchar](255) NOT NULL,
	[DocPrefix] [nvarchar](50) NULL,
	[DocValue] [nvarchar](50) NOT NULL,
	[Active] [int] NULL,
	[UDNMandatory] [tinyint] NULL,
 CONSTRAINT [PK_tblMastDocSeries] PRIMARY KEY NONCLUSTERED 
(
	[TranName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_MastDocSeries]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_MastDocSeries] ON [dbo].[tblMastDocSeries]
(
	[DocID] ASC,
	[TranName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMasterCustVendHistory]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMasterCustVendHistory](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[FormID] [smallint] NULL,
	[IdentID] [int] NULL,
	[Code] [nvarchar](255) NULL,
	[Name] [nvarchar](255) NULL,
	[BAdd1] [nvarchar](255) NULL,
	[BAdd2] [nvarchar](255) NULL,
	[BAdd3] [nvarchar](255) NULL,
	[SAdd1] [nvarchar](255) NULL,
	[SAdd2] [nvarchar](255) NULL,
	[SAdd3] [nvarchar](255) NULL,
	[ContPerson] [nvarchar](255) NULL,
	[Ph1] [nvarchar](255) NULL,
	[Ph2] [nvarchar](255) NULL,
	[Mob1] [nvarchar](255) NULL,
	[Mob2] [nvarchar](255) NULL,
	[Email] [nvarchar](255) NULL,
	[Tin] [nvarchar](255) NULL,
	[CST] [nvarchar](255) NULL,
	[CSTDate] [date] NULL,
	[PANNO] [nvarchar](255) NULL,
	[ServTaxNo] [nvarchar](255) NULL,
	[FSSAINo] [nvarchar](255) NULL,
	[AadharNo] [nvarchar](255) NULL,
	[StateID] [smallint] NULL,
	[IfRegister] [smallint] NULL,
	[GSTIN] [nvarchar](255) NULL,
	[TaxTypeId] [smallint] NULL,
	[AreaId] [smallint] NULL,
	[Pincode] [nvarchar](255) NULL,
	[CreditTermId] [smallint] NULL,
	[PaymentModeId] [smallint] NULL,
	[Outvalue] [decimal](25, 6) NULL,
	[Overdueinv] [int] NULL,
	[TName] [nvarchar](255) NULL,
	[TBilladd1] [nvarchar](255) NULL,
	[TBilladd2] [nvarchar](255) NULL,
	[TBilladd3] [nvarchar](255) NULL,
	[TContPern] [nvarchar](255) NULL,
	[Active] [smallint] NULL,
	[Cdate] [datetime] NULL,
	[Mdate] [datetime] NULL,
	[Cby] [smallint] NULL,
	[Mby] [smallint] NULL,
	[AccountID] [int] NULL,
	[ReamarkVDOB] [nvarchar](255) NULL,
	[PriceIDWeekCycle] [smallint] NULL,
	[HierarchyID] [smallint] NULL,
	[CustTypeID] [smallint] NULL,
	[OwnerName] [nvarchar](255) NULL,
	[AUDisc] [smallint] NULL,
	[Discount] [decimal](25, 6) NULL,
	[Creditlimval] [decimal](25, 6) NULL,
	[Creditliminv] [int] NULL,
	[Credlimout] [decimal](25, 6) NULL,
	[Sysava] [smallint] NULL,
	[TrackPoint] [int] NULL,
	[ClosingTrackPoint] [decimal](25, 6) NULL,
	[OverducInvCount] [int] NULL,
	[TCSTax] [bit] NULL,
	[Latitude] [nvarchar](255) NULL,
	[Longtitude] [nvarchar](255) NULL,
	[Distance] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMasterHistoryData]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMasterHistoryData](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[FormID] [smallint] NULL,
	[IdentID] [int] NULL,
	[Name] [nvarchar](255) NULL,
	[Column1] [nvarchar](255) NULL,
	[Column2] [nvarchar](255) NULL,
	[Column3] [nvarchar](255) NULL,
	[Column4] [nvarchar](255) NULL,
	[Column5] [nvarchar](255) NULL,
	[Column6] [nvarchar](255) NULL,
	[Column7] [nvarchar](255) NULL,
	[Column8] [nvarchar](255) NULL,
	[Column9] [nvarchar](255) NULL,
	[Column10] [nvarchar](255) NULL,
	[Column11] [nvarchar](255) NULL,
	[Column12] [nvarchar](255) NULL,
	[Active] [tinyint] NULL,
	[Cby] [smallint] NULL,
	[CDate] [datetime] NULL,
	[Mby] [smallint] NULL,
	[MDate] [datetime] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_tblIDFIDIDENT]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_tblIDFIDIDENT] ON [dbo].[tblMasterHistoryData]
(
	[ID] ASC,
	[FormID] ASC,
	[IdentID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMasterHistoryDataDetail]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMasterHistoryDataDetail](
	[HID] [int] NULL,
	[DFormID] [smallint] NULL,
	[HIdentID] [int] NULL,
	[DColumn1] [nvarchar](255) NULL,
	[DColumn2] [nvarchar](255) NULL,
	[DColumn3] [nvarchar](255) NULL,
	[DColumn4] [nvarchar](255) NULL,
	[DColumn5] [nvarchar](255) NULL,
	[DColumn6] [nvarchar](255) NULL,
	[DColumn7] [nvarchar](255) NULL,
	[DColumn8] [nvarchar](255) NULL,
	[DColumn9] [nvarchar](255) NULL,
	[DColumn10] [nvarchar](255) NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMasterHistoryTables]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMasterHistoryTables](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[FormName] [nvarchar](255) NULL,
	[Active] [smallint] NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastGift]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastGift](
	[GiftID] [int] IDENTITY(1,1) NOT NULL,
	[Gift Name] [nvarchar](255) NULL,
	[Gift Points] [int] NULL,
	[Active] [int] NULL,
	[cBy] [int] NULL,
	[cDate] [datetime] NULL,
	[mBy] [int] NULL,
	[mDate] [datetime] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_MastGift]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_MastGift] ON [dbo].[tblMastGift]
(
	[GiftID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastHieraryDataDef]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastHieraryDataDef](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](max) NULL,
	[ParentID] [int] NULL,
	[LevelID] [tinyint] NULL,
	[MastTypeID] [smallint] NULL,
	[CBy] [smallint] NULL,
	[CDate] [datetime] NULL,
	[MBy] [smallint] NULL,
	[MDate] [datetime] NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastLocation]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastLocation](
	[LocationId] [int] IDENTITY(1,1) NOT NULL,
	[LocationName] [nvarchar](255) NOT NULL,
	[Active] [int] NOT NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
 CONSTRAINT [PK_tblmastLocation] PRIMARY KEY NONCLUSTERED 
(
	[LocationName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblmastLogin]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblmastLogin](
	[LoginId] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](255) NOT NULL,
	[Password] [nvarchar](255) NULL,
	[permission] [int] NULL,
 CONSTRAINT [PK__tblmastL__737584F7671F4F74] PRIMARY KEY NONCLUSTERED 
(
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastManufacturer]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastManufacturer](
	[ManufacturerId] [int] IDENTITY(1,1) NOT NULL,
	[ManufacturerName] [nvarchar](255) NOT NULL,
	[Active] [int] NOT NULL,
	[CDate] [datetime] NULL,
	[MDate] [datetime] NULL,
	[CBy] [nvarchar](30) NULL,
	[MBy] [nvarchar](30) NULL,
 CONSTRAINT [PK_tblmastManufacturer] PRIMARY KEY NONCLUSTERED 
(
	[ManufacturerName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_MastManufacturer]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_MastManufacturer] ON [dbo].[tblMastManufacturer]
(
	[ManufacturerId] ASC,
	[ManufacturerName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastMenus]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastMenus](
	[MenuId] [int] NULL,
	[MenuName] [nvarchar](255) NOT NULL,
	[MenuParentId] [int] NULL,
	[MenuChildLevel] [int] NULL,
	[MenuTree] [int] NULL,
	[LocationName] [nvarchar](255) NULL,
	[Permission] [nvarchar](255) NULL,
	[ShortCutKey] [nvarchar](max) NULL,
	[Active] [int] NULL,
	[IsReport] [int] NULL,
	[WideSearch] [int] NULL,
 CONSTRAINT [PK_tblMastMenus] PRIMARY KEY NONCLUSTERED 
(
	[MenuName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_MastMenus]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_MastMenus] ON [dbo].[tblMastMenus]
(
	[MenuId] ASC,
	[MenuName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastProduct]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastProduct](
	[ProdID] [int] IDENTITY(1,1) NOT NULL,
	[ProdCode] [nvarchar](255) NOT NULL,
	[ProdName] [nvarchar](255) NOT NULL,
	[EAN] [nvarchar](255) NULL,
	[UDC] [nvarchar](255) NULL,
	[UDN] [nvarchar](255) NULL,
	[UomGroupID] [int] NOT NULL,
	[BaseUomID] [int] NOT NULL,
	[PriceUomID] [int] NOT NULL,
	[PriceMRPID] [int] NOT NULL,
	[PurchaseUomID] [int] NOT NULL,
	[SalesUomID] [int] NOT NULL,
	[BrandID] [int] NOT NULL,
	[CategoryID] [int] NOT NULL,
	[MfrID] [int] NOT NULL,
	[VendorID] [int] NULL,
	[PurchaseTaxId] [int] NOT NULL,
	[SalesTaxId] [int] NOT NULL,
	[TrackBatch] [int] NOT NULL,
	[TrackPDK] [int] NOT NULL,
	[TrackInventory] [int] NOT NULL,
	[TrackSerial] [int] NOT NULL,
	[DateFormat] [int] NOT NULL,
	[PurchasePrice] [decimal](25, 6) NULL,
	[SellingPrice] [decimal](25, 6) NULL,
	[EndCustomerPrice] [decimal](25, 6) NULL,
	[MRP] [decimal](25, 6) NULL,
	[SPLPrice] [decimal](25, 6) NULL,
	[ProductDisc] [decimal](25, 6) NULL,
	[AllowUserDisc] [decimal](25, 6) NULL,
	[MinOrderHand] [int] NULL,
	[MinOrderQuantity] [int] NULL,
	[LocationId] [int] NULL,
	[Active] [int] NOT NULL,
	[Remark1] [nvarchar](255) NULL,
	[HSCCode] [nvarchar](255) NULL,
	[WebOrder] [bigint] NULL,
	[Barcode] [int] NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
	[BarcodeUomId] [int] NULL,
	[BarcodePriceId] [int] NULL,
	[ExpiryDays] [int] NULL,
	[ReportingUom] [int] NULL,
	[ReportingQty] [decimal](25, 6) NOT NULL,
	[TProdCode] [nvarchar](255) NULL,
	[TProdName] [nvarchar](255) NULL,
	[TEAN] [nvarchar](255) NULL,
	[TUDC] [nvarchar](255) NULL,
	[TUDN] [nvarchar](255) NULL,
	[ChargesPern] [decimal](25, 6) NULL,
 CONSTRAINT [PK_tblMastProduct] PRIMARY KEY NONCLUSTERED 
(
	[ProdName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UX_EAN] UNIQUE NONCLUSTERED 
(
	[EAN] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UX_ProdCode] UNIQUE NONCLUSTERED 
(
	[ProdCode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UX_ProdName] UNIQUE NONCLUSTERED 
(
	[ProdName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_MastProduct]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_MastProduct] ON [dbo].[tblMastProduct]
(
	[ProdID] ASC,
	[ProdCode] ASC,
	[MfrID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastProductGroup]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastProductGroup](
	[ProductGroupId] [int] IDENTITY(1,1) NOT NULL,
	[ProductGroupName] [nvarchar](255) NOT NULL,
	[Active] [int] NOT NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[Mdate] [datetime] NULL,
 CONSTRAINT [PK__tblmastP__368FCCC624485945] PRIMARY KEY NONCLUSTERED 
(
	[ProductGroupName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_MastProductGroup]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_MastProductGroup] ON [dbo].[tblMastProductGroup]
(
	[ProductGroupId] ASC,
	[ProductGroupName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblmastProductGroupandMapping]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblmastProductGroupandMapping](
	[proGM] [int] IDENTITY(1,1) NOT NULL,
	[ProductGroupId] [int] NULL,
	[ProductId] [int] NULL,
	[CDate] [datetime] NULL,
	[MDate] [datetime] NULL,
	[CBy] [nvarchar](255) NULL,
	[MBy] [nvarchar](255) NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_mastProductGroupandMapping]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_mastProductGroupandMapping] ON [dbo].[tblmastProductGroupandMapping]
(
	[ProductGroupId] ASC,
	[ProductId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastProductHistory]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastProductHistory](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[ProdID] [int] NOT NULL,
	[ProdCode] [nvarchar](255) NOT NULL,
	[ProdName] [nvarchar](255) NOT NULL,
	[EAN] [nvarchar](255) NULL,
	[UDC] [nvarchar](255) NULL,
	[UDN] [nvarchar](255) NULL,
	[UomGroupID] [int] NOT NULL,
	[BaseUomID] [int] NOT NULL,
	[PriceUomID] [int] NOT NULL,
	[PriceMRPID] [int] NOT NULL,
	[PurchaseUomID] [int] NOT NULL,
	[SalesUomID] [int] NOT NULL,
	[BrandID] [int] NOT NULL,
	[CategoryID] [int] NOT NULL,
	[MfrID] [int] NOT NULL,
	[VendorID] [int] NULL,
	[PurchaseTaxId] [int] NOT NULL,
	[SalesTaxId] [int] NOT NULL,
	[TrackBatch] [int] NOT NULL,
	[TrackPDK] [int] NOT NULL,
	[TrackInventory] [int] NOT NULL,
	[TrackSerial] [int] NOT NULL,
	[DateFormat] [int] NOT NULL,
	[PurchasePrice] [decimal](25, 6) NULL,
	[SellingPrice] [decimal](25, 6) NULL,
	[EndCustomerPrice] [decimal](25, 6) NULL,
	[MRP] [decimal](25, 6) NULL,
	[SPLPrice] [decimal](25, 6) NULL,
	[ProductDisc] [decimal](25, 6) NULL,
	[AllowUserDisc] [decimal](25, 6) NULL,
	[MinOrderHand] [int] NULL,
	[MinOrderQuantity] [int] NULL,
	[LocationId] [int] NULL,
	[Active] [int] NOT NULL,
	[Remark1] [nvarchar](255) NULL,
	[HSCCode] [nvarchar](255) NULL,
	[WebOrder] [bigint] NULL,
	[Barcode] [int] NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
	[BarcodeUomId] [int] NULL,
	[BarcodePriceId] [int] NULL,
	[ExpiryDays] [int] NULL,
	[ReportingUom] [int] NULL,
	[ReportingQty] [decimal](25, 6) NOT NULL,
	[TProdCode] [nvarchar](255) NULL,
	[TProdName] [nvarchar](255) NULL,
	[TEAN] [nvarchar](255) NULL,
	[TUDC] [nvarchar](255) NULL,
	[TUDN] [nvarchar](255) NULL,
	[ChargesPern] [decimal](25, 6) NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastReason]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastReason](
	[ReasonId] [int] IDENTITY(1,1) NOT NULL,
	[ReasonName] [nvarchar](255) NOT NULL,
	[Active] [int] NOT NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
 CONSTRAINT [PK_tblmastReason] PRIMARY KEY NONCLUSTERED 
(
	[ReasonName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_MastReason]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_MastReason] ON [dbo].[tblMastReason]
(
	[ReasonId] ASC,
	[ReasonName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastReturnType]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastReturnType](
	[RTID] [int] IDENTITY(1,1) NOT NULL,
	[Discription] [nvarchar](255) NULL,
	[Sales/Damage Rtn] [int] NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
	[Active] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_MastReturnType]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_MastReturnType] ON [dbo].[tblMastReturnType]
(
	[RTID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastSalesMan]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastSalesMan](
	[SalesmanId] [int] IDENTITY(1,1) NOT NULL,
	[SalesmanName] [nvarchar](255) NOT NULL,
	[DOB] [date] NULL,
	[ExperienceMonth] [nvarchar](50) NULL,
	[ExperienceYear] [nvarchar](50) NULL,
	[MobileNo] [nvarchar](50) NULL,
	[LandlineNo] [nvarchar](50) NULL,
	[Address1] [nvarchar](255) NULL,
	[Address2] [nvarchar](255) NULL,
	[Address3] [nvarchar](255) NULL,
	[SalesmanGroupID] [int] NULL,
	[Active] [int] NULL,
	[CDate] [datetime] NULL,
	[MDate] [datetime] NULL,
	[CBy] [int] NULL,
	[MBy] [int] NULL,
	[AccountId] [int] NOT NULL,
	[AadharNo] [nvarchar](20) NULL,
	[PANNumber] [nvarchar](20) NULL,
	[TSalesmanName] [nvarchar](255) NULL,
 CONSTRAINT [PK_tblMastSalesMan] PRIMARY KEY NONCLUSTERED 
(
	[SalesmanName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastSalesManGroup]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastSalesManGroup](
	[SalesManGroupId] [int] IDENTITY(1,1) NOT NULL,
	[SalesManGroupName] [nvarchar](255) NOT NULL,
	[Active] [int] NOT NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
 CONSTRAINT [PK_tblmastSalesManGroup] PRIMARY KEY NONCLUSTERED 
(
	[SalesManGroupName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_MastSalesManGroup]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_MastSalesManGroup] ON [dbo].[tblMastSalesManGroup]
(
	[SalesManGroupId] ASC,
	[SalesManGroupName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastSchemeDiscountDetail]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastSchemeDiscountDetail](
	[SchemeID] [int] NULL,
	[CustID] [int] NULL,
	[ProdID] [int] NULL,
	[ProdDisc] [decimal](25, 6) NULL,
	[ProdDiscAmt] [decimal](25, 6) NULL,
	[TradeDiscPern] [decimal](25, 6) NULL,
	[TradeDiscAmt] [decimal](25, 6) NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_MastSchemeDiscountDetail]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_MastSchemeDiscountDetail] ON [dbo].[tblMastSchemeDiscountDetail]
(
	[SchemeID] ASC,
	[ProdID] ASC,
	[CustID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastSchemeDiscountHeader]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastSchemeDiscountHeader](
	[SchemeID] [int] IDENTITY(1,1) NOT NULL,
	[SchemeName] [nvarchar](255) NULL,
	[IsReplace] [int] NULL,
	[FromDate] [date] NULL,
	[ToDate] [date] NULL,
	[Active] [int] NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
	[Status] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_MastSchemeDiscountHeader]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_MastSchemeDiscountHeader] ON [dbo].[tblMastSchemeDiscountHeader]
(
	[SchemeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastService]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastService](
	[ServiceID] [int] IDENTITY(1,1) NOT NULL,
	[ServiceName] [nvarchar](255) NOT NULL,
	[TaxId] [int] NULL,
	[SacCode] [nvarchar](10) NULL,
	[Active] [int] NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
	[Inwardprice] [decimal](25, 6) NULL,
	[Outwardprice] [decimal](25, 6) NULL
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_MastService]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_MastService] ON [dbo].[tblMastService]
(
	[ServiceID] ASC,
	[ServiceName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastTax]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastTax](
	[TaxID] [int] IDENTITY(1,1) NOT NULL,
	[TaxName] [nvarchar](255) NOT NULL,
	[VAT] [decimal](25, 6) NULL,
	[CST] [decimal](25, 6) NULL,
	[GST] [decimal](25, 6) NULL,
	[ST] [decimal](25, 6) NULL,
	[Active] [int] NULL,
	[Cby] [int] NULL,
	[Cdate] [datetime] NULL,
	[Mby] [int] NULL,
	[Mdate] [datetime] NULL,
	[IGST] [decimal](25, 6) NULL,
	[GUOM] [decimal](25, 6) NOT NULL,
	[IUOM] [decimal](25, 6) NOT NULL,
 CONSTRAINT [PK_tblMastTax] PRIMARY KEY NONCLUSTERED 
(
	[TaxName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastTaxComponent]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastTaxComponent](
	[TaxId] [int] IDENTITY(1,1) NOT NULL,
	[TaxName] [nvarchar](255) NOT NULL,
	[TaxValue] [decimal](25, 6) NOT NULL,
	[Active] [int] NOT NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
 CONSTRAINT [PK__tblMastT__C281204C5C8CB268] PRIMARY KEY NONCLUSTERED 
(
	[TaxName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastTaxDetail]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastTaxDetail](
	[TaxDetialID] [int] IDENTITY(1,1) NOT NULL,
	[TaxID] [int] NOT NULL,
	[TaxTypeID] [int] NOT NULL,
	[TaxCompID] [int] NOT NULL,
	[TaxRate] [decimal](25, 6) NOT NULL,
	[AppOn] [int] NOT NULL,
	[PartOff] [int] NOT NULL,
	[CumulativeTax] [decimal](25, 6) NOT NULL,
	[GSTTaxType] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_MastTaxDetail]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_MastTaxDetail] ON [dbo].[tblMastTaxDetail]
(
	[TaxDetialID] ASC,
	[TaxCompID] ASC,
	[TaxTypeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastTaxType]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastTaxType](
	[TaxTypeID] [int] IDENTITY(1,1) NOT NULL,
	[TaxTypeName] [nvarchar](50) NOT NULL,
	[Active] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_MastTaxType]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_MastTaxType] ON [dbo].[tblMastTaxType]
(
	[TaxTypeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastTDSInfo]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastTDSInfo](
	[TDSID] [int] IDENTITY(1,1) NOT NULL,
	[Section] [nvarchar](255) NULL,
	[Nature of Payment] [nvarchar](255) NULL,
	[Cut Off Rs] [decimal](25, 6) NULL,
	[Indi/HUF/Other] [decimal](25, 6) NULL,
	[Active] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_MastTDSInfo]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_MastTDSInfo] ON [dbo].[tblMastTDSInfo]
(
	[TDSID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastUom]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastUom](
	[UOMMastID] [int] IDENTITY(1,1) NOT NULL,
	[UomName] [nvarchar](255) NOT NULL,
	[Active] [int] NOT NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
	[GSTUomName] [nvarchar](100) NULL,
 CONSTRAINT [PK_tblmastUom] PRIMARY KEY NONCLUSTERED 
(
	[UomName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_MastUom]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_MastUom] ON [dbo].[tblMastUom]
(
	[UOMMastID] ASC,
	[UomName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastUomGroup]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastUomGroup](
	[UomGroupID] [int] IDENTITY(1,1) NOT NULL,
	[UomDescription] [nvarchar](50) NOT NULL,
	[Active] [int] NOT NULL,
	[CreatedBy] [int] NULL,
	[CreationDate] [datetime] NULL,
	[ModifiedBy] [int] NULL,
	[ModifiedDate] [datetime] NULL,
 CONSTRAINT [PK_tblMastUomGroup] PRIMARY KEY NONCLUSTERED 
(
	[UomDescription] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_tblMastUomGroup]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_tblMastUomGroup] ON [dbo].[tblMastUomGroup]
(
	[UomGroupID] ASC,
	[UomDescription] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastUomGroupDetail]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastUomGroupDetail](
	[UOMGroupDetailID] [int] IDENTITY(1,1) NOT NULL,
	[UOMGroupID] [int] NOT NULL,
	[UOMMastID] [int] NOT NULL,
	[ConversionRate] [decimal](25, 6) NULL,
	[BaseUomId] [int] NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_MastUomGroupDetail]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_MastUomGroupDetail] ON [dbo].[tblMastUomGroupDetail]
(
	[UOMGroupID] ASC,
	[UOMMastID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastUserDefineNoDetail]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastUserDefineNoDetail](
	[UDNId] [int] NULL,
	[UserId] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastUserDefineNoHeader]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastUserDefineNoHeader](
	[UDNId] [int] IDENTITY(1,1) NOT NULL,
	[TranId] [int] NULL,
	[DocName] [nvarchar](255) NOT NULL,
	[DocPrefix] [nvarchar](255) NULL,
	[DocValue] [int] NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_MastUserDefineNoHeader]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_MastUserDefineNoHeader] ON [dbo].[tblMastUserDefineNoHeader]
(
	[UDNId] ASC,
	[TranId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMastVendor]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMastVendor](
	[vid] [int] IDENTITY(1,1) NOT NULL,
	[vcode] [nvarchar](255) NOT NULL,
	[vname] [nvarchar](255) NOT NULL,
	[billadd1] [nvarchar](255) NULL,
	[billadd2] [nvarchar](255) NULL,
	[billadd3] [nvarchar](255) NULL,
	[shipadd1] [nvarchar](255) NULL,
	[shipadd2] [nvarchar](255) NULL,
	[shipadd3] [nvarchar](255) NULL,
	[contactper] [nvarchar](255) NULL,
	[ph1] [nvarchar](255) NULL,
	[ph2] [nvarchar](255) NULL,
	[mob1] [nvarchar](255) NULL,
	[mob2] [nvarchar](255) NULL,
	[email] [nvarchar](255) NULL,
	[tin] [nvarchar](255) NULL,
	[cst] [nvarchar](255) NULL,
	[cstdate] [date] NULL,
	[panno] [nvarchar](255) NULL,
	[servtaxno] [nvarchar](255) NULL,
	[fssino] [nvarchar](255) NULL,
	[taxtypeid] [int] NOT NULL,
	[areaid] [int] NULL,
	[pincode] [nvarchar](255) NULL,
	[credittermid] [int] NULL,
	[paymentmde] [int] NULL,
	[outvalue] [decimal](25, 6) NULL,
	[overdueinv] [int] NULL,
	[active] [int] NOT NULL,
	[cdate] [datetime] NULL,
	[mdate] [datetime] NULL,
	[cby] [int] NULL,
	[mby] [int] NULL,
	[AccountID] [int] NULL,
	[VendDOB] [date] NULL,
	[WeekCycle] [int] NULL,
	[AadharNo] [nvarchar](20) NULL,
	[StateID] [int] NULL,
	[IfRegister] [int] NULL,
	[GSTIN] [nvarchar](20) NULL,
	[TVendName] [nvarchar](255) NULL,
	[TBilladd1] [nvarchar](255) NULL,
	[TBilladd2] [nvarchar](255) NULL,
	[TBilladd3] [nvarchar](255) NULL,
	[TContPern] [nvarchar](255) NULL,
 CONSTRAINT [PK_tblMastVendor] PRIMARY KEY NONCLUSTERED 
(
	[vname] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_MastVendor]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_MastVendor] ON [dbo].[tblMastVendor]
(
	[vid] ASC,
	[AccountID] ASC,
	[vname] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblmastvendoraccount]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblmastvendoraccount](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[vid] [int] NULL,
	[accname] [nvarchar](255) NULL,
	[accno] [nvarchar](255) NULL,
	[bankname] [nvarchar](255) NULL,
	[ifsccode] [nvarchar](255) NULL,
	[mirc] [nvarchar](255) NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_mastvendoraccount]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_mastvendoraccount] ON [dbo].[tblmastvendoraccount]
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMessageInfo]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMessageInfo](
	[id] [int] IDENTITY(0,1) NOT NULL,
	[MsgName] [nvarchar](255) NOT NULL,
 CONSTRAINT [PK_tblMessageInfo] PRIMARY KEY NONCLUSTERED 
(
	[MsgName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_MessageInfo]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_MessageInfo] ON [dbo].[tblMessageInfo]
(
	[id] ASC,
	[MsgName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblMessages]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblMessages](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[Message] [nvarchar](max) NULL,
	[AssignUserID] [int] NULL,
	[Status] [int] NULL,
	[Cby] [int] NULL,
	[CDate] [datetime] NULL,
	[StatusChangeBy] [int] NULL,
	[StatusChangeDate] [datetime] NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblModifyHistroy]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblModifyHistroy](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[CustID] [int] NULL,
	[PreviousLat] [nvarchar](255) NULL,
	[PreviousLong] [nvarchar](255) NULL,
	[CurrentLat] [nvarchar](255) NULL,
	[CurrentLong] [nvarchar](255) NULL,
	[ModifyFrom] [tinyint] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblNoteDetails]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblNoteDetails](
	[Ident] [int] IDENTITY(1,1) NOT NULL,
	[DocId] [nvarchar](255) NOT NULL,
	[DocPrefix] [int] NOT NULL,
	[DocValue] [int] NOT NULL,
	[DocDate] [date] NOT NULL,
	[DocRefNo] [nvarchar](50) NULL,
	[PartyId] [int] NOT NULL,
	[AccID] [int] NOT NULL,
	[NoteValue] [decimal](25, 6) NOT NULL,
	[Balance] [decimal](25, 6) NOT NULL,
	[Remark] [nvarchar](255) NULL,
	[Narration] [nvarchar](255) NULL,
	[Status] [int] NOT NULL,
	[JERefId] [int] NULL,
	[UDFId] [int] NULL,
	[UDFDocId] [nvarchar](255) NULL,
	[UDFDocPrefix] [nvarchar](255) NULL,
	[UDFDocValue] [int] NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
	[ClBy] [int] NULL,
	[ClDate] [datetime] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_NoteDetails]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_NoteDetails] ON [dbo].[tblNoteDetails]
(
	[DocDate] ASC,
	[PartyId] ASC,
	[AccID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblOrgHierarchyLevel]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblOrgHierarchyLevel](
	[OrgLevelId] [int] NULL,
	[OrgLevelName] [nvarchar](50) NOT NULL,
	[CBy] [int] NULL,
	[Cdate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
 CONSTRAINT [PK_tblOrgHierarchyLevel] PRIMARY KEY NONCLUSTERED 
(
	[OrgLevelName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_OrgHierarchyLevel]    Script Date: 31/03/2026 07:14:10 PM ******/
CREATE CLUSTERED INDEX [IX_OrgHierarchyLevel] ON [dbo].[tblOrgHierarchyLevel]
(
	[OrgLevelId] ASC,
	[OrgLevelName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblOrgHierarchyLevelDefn]    Script Date: 31/03/2026 07:14:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblOrgHierarchyLevelDefn](
	[OrganizationID] [int] IDENTITY(1,1) NOT NULL,
	[OrganizationName] [nvarchar](255) NOT NULL,
	[OrganizationParentID] [int] NULL,
	[OrganizationLevel] [int] NULL,
	[CBy] [int] NULL,
	[Cdate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblParameterInfo]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblParameterInfo](
	[ParameterId] [int] IDENTITY(1,1) NOT NULL,
	[ReportId] [int] NULL,
	[ParameterName] [nvarchar](255) NOT NULL,
	[ParameterType] [nvarchar](255) NOT NULL,
	[ParameterDefaultValue] [nvarchar](255) NOT NULL,
	[ParameterReferenceValue] [nvarchar](255) NOT NULL,
	[IsMandatory] [int] NULL,
	[ParamOrder] [int] NOT NULL,
	[ProcedureOrder] [int] NULL,
	[ParamQuery] [nvarchar](max) NULL,
	[KeyPressValidation] [int] NULL,
	[ComboBoxMode] [int] NULL,
	[TextChangeParams] [nvarchar](255) NULL,
	[PageUpParams] [nvarchar](255) NULL,
	[PageDownParams] [nvarchar](255) NULL,
	[AutoListDispColumn] [int] NULL,
	[DefaultParamOrder] [int] NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Index [IX_ParameterInfo]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_ParameterInfo] ON [dbo].[tblParameterInfo]
(
	[ParameterId] ASC,
	[ReportId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblPaymentMode]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblPaymentMode](
	[Id] [int] NULL,
	[PaymentMode] [nvarchar](50) NOT NULL,
	[Active] [int] NULL,
	[Orderby] [int] NULL,
	[PayCode] [nvarchar](10) NULL,
 CONSTRAINT [PK__tblPayme__D014759E282DF8C2] PRIMARY KEY NONCLUSTERED 
(
	[PaymentMode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblPaymentPMDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblPaymentPMDetail](
	[PYID] [int] NOT NULL,
	[PYAmt] [decimal](25, 6) NOT NULL,
	[PaymentTermID] [int] NOT NULL,
	[BankAccID] [int] NULL,
	[ChequeRefNoWithChequeNo] [nvarchar](255) NULL,
	[Cheque/DD Number] [nvarchar](50) NULL,
	[NeftID] [nvarchar](50) NULL,
	[Date] [date] NULL,
	[PayAt] [nvarchar](255) NULL,
	[IfscCode] [nvarchar](11) NULL,
	[BankName] [nvarchar](255) NULL,
	[BranchName] [nvarchar](255) NULL,
	[AmtRecd] [decimal](25, 6) NOT NULL,
	[Status] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_PaymentPMDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_PaymentPMDetail] ON [dbo].[tblPaymentPMDetail]
(
	[PYID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblPriceType]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblPriceType](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[PriceType] [nvarchar](255) NULL,
	[Active] [int] NULL
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_PriceType]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_PriceType] ON [dbo].[tblPriceType]
(
	[Id] ASC,
	[PriceType] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblPrintConfig]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblPrintConfig](
	[PrintID] [int] IDENTITY(1,1) NOT NULL,
	[ConfigName] [nvarchar](255) NOT NULL,
	[TransactionID] [int] NOT NULL,
	[BoxW] [int] NOT NULL,
	[BoxH] [int] NOT NULL,
	[BoxX] [int] NOT NULL,
	[BoxY] [int] NOT NULL,
	[PrintMode] [int] NOT NULL,
	[DetailItemPerPage] [int] NULL,
	[ContinuesPaper] [int] NULL,
	[HeaderOnEP] [int] NULL,
	[FooterOnEP] [int] NULL,
	[PaperType] [nvarchar](255) NULL,
	[PaperSizeType] [nvarchar](255) NULL,
	[Active] [int] NOT NULL,
	[CBy] [int] NULL,
	[MBy] [int] NULL,
	[Cdate] [datetime] NULL,
	[Mdate] [datetime] NULL,
	[BodyLineSpace] [int] NULL,
	[LineFeed] [int] NULL,
	[IncludeCut] [int] NULL,
	[WebPrint] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_PrintConfig]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_PrintConfig] ON [dbo].[tblPrintConfig]
(
	[PrintID] ASC,
	[TransactionID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblPrintConfigDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblPrintConfigDetail](
	[PrintDetailID] [int] IDENTITY(1,1) NOT NULL,
	[PrintID] [int] NOT NULL,
	[ctrlName] [nvarchar](max) NULL,
	[ctrlWidth] [int] NOT NULL,
	[ctrlHeight] [int] NOT NULL,
	[ctrlXposition] [int] NOT NULL,
	[ctrlYposition] [int] NOT NULL,
	[SourceName] [nvarchar](255) NULL,
	[FontName] [nvarchar](255) NULL,
	[FontSize] [int] NULL,
	[FontStyle] [int] NULL,
	[Type] [nvarchar](255) NULL,
	[Footer] [int] NULL,
	[Bold] [int] NULL,
	[Italic] [int] NULL,
	[Underline] [int] NULL,
	[Align] [int] NULL,
	[ImageSource] [image] NULL,
	[QRCodeValue] [nvarchar](max) NULL,
	[FontColor] [nvarchar](100) NULL,
	[WrapText] [tinyint] NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Index [IX_PrintConfigDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_PrintConfigDetail] ON [dbo].[tblPrintConfigDetail]
(
	[PrintDetailID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblPrinterConfig]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblPrinterConfig](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[MechineName] [nvarchar](255) NULL,
	[MotherBoardSerialNumber] [nvarchar](255) NOT NULL,
	[TransID] [int] NULL,
	[ConfigID] [int] NULL,
	[PrinterName] [nvarchar](255) NULL,
	[DefaultConfig] [int] NULL,
	[Print] [int] NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
	[NoCopies] [int] NULL,
	[EmailYesNo] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_PrinterConfig]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_PrinterConfig] ON [dbo].[tblPrinterConfig]
(
	[TransID] ASC,
	[ConfigID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblPrintMesureUnit]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblPrintMesureUnit](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Mesuring] [nchar](20) NOT NULL,
 CONSTRAINT [PK_tblPrintMesureUnit] PRIMARY KEY NONCLUSTERED 
(
	[Mesuring] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblPrintPaperSize]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblPrintPaperSize](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[PaperSize] [nvarchar](255) NOT NULL,
	[MesuringUnit] [int] NOT NULL,
	[Width] [decimal](25, 6) NULL,
	[Height] [decimal](25, 6) NULL,
	[Active] [int] NOT NULL,
 CONSTRAINT [PK_tblPrintPaperSize] PRIMARY KEY NONCLUSTERED 
(
	[PaperSize] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblProcedureInfo]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblProcedureInfo](
	[ProcId] [int] IDENTITY(1,1) NOT NULL,
	[ReportId] [int] NULL,
	[HeaderProcName] [nvarchar](255) NULL,
	[FooterProcName] [nvarchar](255) NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_ProcedureInfo]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_ProcedureInfo] ON [dbo].[tblProcedureInfo]
(
	[ProcId] ASC,
	[ReportId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblProdInventory]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblProdInventory](
	[InventoryId] [int] IDENTITY(1,1) NOT NULL,
	[DocValue] [int] NULL,
	[ProdId] [int] NOT NULL,
	[TranId] [int] NULL,
	[TransDate] [date] NULL,
	[RecdQty] [decimal](25, 6) NULL,
	[RecdFreeQty] [decimal](25, 6) NULL,
	[RecdDmgQty] [decimal](25, 6) NULL,
	[ActualQty] [decimal](25, 6) NULL,
	[ActualFreeQty] [decimal](25, 6) NULL,
	[ActualDmgQty] [decimal](25, 6) NULL,
	[PRQty] [decimal](25, 6) NULL,
	[PRFreeQty] [decimal](25, 6) NULL,
	[PRDmgQty] [decimal](25, 6) NULL,
	[SRQty] [decimal](25, 6) NULL,
	[SRFreeQty] [decimal](25, 6) NULL,
	[SRDmgQty] [decimal](25, 6) NULL,
	[BatchNumber] [nvarchar](50) NULL,
	[PkgDate] [date] NULL,
	[ExpiryDate] [date] NULL,
	[PurchasePrice] [decimal](25, 6) NULL,
	[SalesPrice] [decimal](25, 6) NULL,
	[ECP] [decimal](25, 6) NULL,
	[MRP] [decimal](25, 6) NULL,
	[SPLPrice] [decimal](25, 6) NULL,
	[TaxId] [int] NULL,
	[TaxTypeId] [int] NULL,
	[TaxValue] [decimal](25, 6) NULL,
	[MRPONPrice] [decimal](25, 6) NULL,
	[InOutQty] [decimal](25, 6) NULL,
	[InOutFree] [decimal](25, 6) NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_ProdInventory]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_ProdInventory] ON [dbo].[tblProdInventory]
(
	[InventoryId] ASC,
	[ProdId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblProdInventoryBackUp]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblProdInventoryBackUp](
	[InventoryId] [int] IDENTITY(1,1) NOT NULL,
	[DocValue] [int] NULL,
	[ProdId] [int] NOT NULL,
	[TransType] [nvarchar](255) NULL,
	[TransDate] [date] NULL,
	[RecdQty] [int] NULL,
	[RecdFreeQty] [int] NULL,
	[RecdDmgQty] [int] NULL,
	[ActualQty] [int] NULL,
	[ActualFreeQty] [int] NULL,
	[ActualDmgQty] [int] NULL,
	[PRQty] [int] NULL,
	[PRFreeQty] [int] NULL,
	[PRDmgQty] [int] NULL,
	[SRQty] [int] NULL,
	[SRFreeQty] [int] NULL,
	[SRDmgQty] [int] NULL,
	[BatchNumber] [nvarchar](50) NULL,
	[PkgDate] [date] NULL,
	[ExpiryDate] [date] NULL,
	[PurchasePrice] [decimal](25, 6) NULL,
	[SalesPrice] [decimal](25, 6) NULL,
	[ECP] [decimal](25, 6) NULL,
	[MRP] [decimal](25, 6) NULL,
	[SPLPrice] [decimal](25, 6) NULL,
	[TaxId] [int] NULL,
	[TaxTypeId] [int] NULL,
	[TaxValue] [decimal](25, 6) NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblProductHierarchyLevel]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblProductHierarchyLevel](
	[ProdLevelId] [int] NOT NULL,
	[ProdLevelName] [nvarchar](255) NOT NULL,
	[ProdLevelBrand] [int] NOT NULL,
	[ProdLevelSKU] [int] NULL,
	[CBy] [int] NULL,
	[Cdate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
 CONSTRAINT [PK__tblprodH__49653E603429BB53] PRIMARY KEY NONCLUSTERED 
(
	[ProdLevelName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_ProductHierarchyLevel]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_ProductHierarchyLevel] ON [dbo].[tblProductHierarchyLevel]
(
	[ProdLevelId] ASC,
	[ProdLevelName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblProductHierarchyLevelDefn]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblProductHierarchyLevelDefn](
	[ProductID] [int] IDENTITY(1,1) NOT NULL,
	[ProductName] [nvarchar](255) NOT NULL,
	[ProductParentID] [int] NOT NULL,
	[ProductLevel] [int] NOT NULL,
	[CBy] [int] NULL,
	[Cdate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
 CONSTRAINT [PK_tblProductHierarchyLevelDefn] PRIMARY KEY NONCLUSTERED 
(
	[ProductName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_ProductHierarchyLevelDefn]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_ProductHierarchyLevelDefn] ON [dbo].[tblProductHierarchyLevelDefn]
(
	[ProductID] ASC,
	[ProductParentID] ASC,
	[ProductName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblPurchaseOrderDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblPurchaseOrderDetail](
	[PurchaseID] [int] NOT NULL,
	[InventoryID] [int] NULL,
	[ProdID] [int] NULL,
	[PurchasePrice] [decimal](25, 6) NULL,
	[Qty] [decimal](25, 6) NULL,
	[UomID] [int] NULL,
	[TaxID] [int] NULL,
	[TaxPercentage] [decimal](25, 6) NULL,
	[GrossAmt] [decimal](25, 6) NULL,
	[TaxAmt] [decimal](25, 6) NULL,
	[NetAmt] [decimal](25, 6) NULL,
	[Serial] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_PurchaseOrderDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_PurchaseOrderDetail] ON [dbo].[tblPurchaseOrderDetail]
(
	[PurchaseID] ASC,
	[ProdID] ASC,
	[TaxID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblPurchaseOrderHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblPurchaseOrderHeader](
	[PurchaseID] [int] IDENTITY(1,1) NOT NULL,
	[DocDate] [date] NULL,
	[DocId] [nvarchar](255) NOT NULL,
	[DocPrefix] [int] NOT NULL,
	[DocValue] [int] NOT NULL,
	[VendorID] [int] NOT NULL,
	[RefNo] [nvarchar](255) NULL,
	[TaxTypeID] [int] NULL,
	[CreditTermID] [int] NULL,
	[ExpectedDeliveryDate] [date] NULL,
	[ShipAddress] [nvarchar](255) NULL,
	[GrossAmt] [decimal](25, 6) NULL,
	[TotalTaxAmt] [decimal](25, 6) NULL,
	[NetAmt] [decimal](25, 6) NULL,
	[RoundOffAmt] [decimal](25, 6) NULL,
	[Status] [int] NULL,
	[UDFId] [int] NULL,
	[UDFDocId] [nvarchar](255) NULL,
	[UDFDocPrefix] [nvarchar](255) NULL,
	[UDFDocValue] [int] NULL,
	[Narration] [nvarchar](255) NULL,
	[GRNId] [int] NULL,
	[Cby] [int] NULL,
	[Cdate] [datetime] NULL,
	[Mby] [int] NULL,
	[Mdate] [datetime] NULL,
	[Clby] [int] NULL,
	[Cldate] [datetime] NULL,
	[Sadd1] [nvarchar](255) NULL,
	[sadd2] [nvarchar](255) NULL,
	[sadd3] [nvarchar](255) NULL,
	[badd1] [nvarchar](255) NULL,
	[badd2] [nvarchar](255) NULL,
	[badd3] [nvarchar](255) NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_PurchaseOrderHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_PurchaseOrderHeader] ON [dbo].[tblPurchaseOrderHeader]
(
	[PurchaseID] ASC,
	[DocDate] ASC,
	[VendorID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblQuickView]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblQuickView](
	[SNO] [int] NULL,
	[Description] [nvarchar](255) NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblQutationDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblQutationDetail](
	[QuationID] [int] NOT NULL,
	[ProdID] [int] NOT NULL,
	[UomGrpId] [int] NULL,
	[UomID] [int] NULL,
	[Qty] [decimal](25, 6) NULL,
	[SalesPrice] [decimal](25, 6) NULL,
	[TaxID] [int] NULL,
	[TaxPercentage] [decimal](25, 6) NULL,
	[GoodsAmt] [decimal](25, 6) NULL,
	[ProdDiscPern] [decimal](25, 6) NULL,
	[TradeDiscAmt] [decimal](25, 6) NULL,
	[AddnlDiscAmt] [decimal](25, 6) NULL,
	[GrossAmt] [decimal](25, 6) NULL,
	[TaxAmt] [decimal](25, 6) NULL,
	[NetAmt] [decimal](25, 6) NULL,
	[Serial] [int] NULL,
	[DetailMRP] [decimal](25, 6) NULL,
	[ProdDiscAmt] [decimal](25, 6) NULL,
	[TradeDiscPern] [decimal](25, 6) NULL,
	[AddnlDiscPern] [decimal](25, 6) NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_tQutationDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_tQutationDetail] ON [dbo].[tblQutationDetail]
(
	[QuationID] ASC,
	[ProdID] ASC,
	[TaxID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblQutationHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblQutationHeader](
	[QuationID] [int] IDENTITY(1,1) NOT NULL,
	[DocDate] [date] NOT NULL,
	[DocId] [nvarchar](255) NOT NULL,
	[DocPrefix] [int] NOT NULL,
	[DocValue] [int] NOT NULL,
	[CustomerID] [int] NOT NULL,
	[RefNo] [nvarchar](255) NULL,
	[TaxTypeID] [int] NULL,
	[ValidityTillDate] [date] NULL,
	[TradeDiscPern] [decimal](25, 6) NULL,
	[TradeDiscAmt] [decimal](25, 6) NULL,
	[AddnlDiscPern] [decimal](25, 6) NULL,
	[AddnlDiscAmt] [decimal](25, 6) NULL,
	[OtherChargePern] [decimal](25, 6) NULL,
	[OtherChargeAmt] [decimal](25, 6) NULL,
	[TotalProdDiscAmt] [decimal](25, 6) NULL,
	[TotalDiscAmt] [decimal](25, 6) NULL,
	[GrossAmt] [decimal](25, 6) NULL,
	[TotalTaxAmt] [decimal](25, 6) NULL,
	[NetAmt] [decimal](25, 6) NULL,
	[RoundOffAmt] [decimal](25, 6) NULL,
	[Status] [int] NULL,
	[UDFId] [int] NULL,
	[UDFDocId] [nvarchar](255) NULL,
	[UDFDocPrefix] [nvarchar](255) NULL,
	[UDFDocValue] [int] NULL,
	[Narration] [nvarchar](255) NULL,
	[Cby] [int] NULL,
	[Cdate] [datetime] NULL,
	[Mby] [int] NULL,
	[Mdate] [datetime] NULL,
	[Clby] [int] NULL,
	[Cldate] [datetime] NULL,
	[DispatchId] [int] NULL,
	[Remark1] [nvarchar](255) NULL,
	[Remark2] [nvarchar](255) NULL,
	[Remark3] [nvarchar](255) NULL,
	[FrightAmt] [decimal](25, 6) NULL,
	[CustAppPriceID] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_QutationHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_QutationHeader] ON [dbo].[tblQutationHeader]
(
	[QuationID] ASC,
	[DocDate] ASC,
	[CustomerID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblRedemptionPointsDetails]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblRedemptionPointsDetails](
	[RedeemID] [int] NULL,
	[GiftID] [int] NULL,
	[GiftPoints] [int] NULL,
	[GiftQty] [int] NULL,
	[Serial] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_RedemptionPointsDetails]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_RedemptionPointsDetails] ON [dbo].[tblRedemptionPointsDetails]
(
	[RedeemID] ASC,
	[GiftID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblRedemptionPointsHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblRedemptionPointsHeader](
	[RedeemID] [int] IDENTITY(1,1) NOT NULL,
	[DocDate] [date] NULL,
	[DocID] [nvarchar](255) NULL,
	[DocPrefix] [int] NULL,
	[DocValue] [int] NULL,
	[CustomerID] [int] NULL,
	[TotalPoints] [decimal](25, 6) NULL,
	[RedeemPoints] [int] NULL,
	[BalancePoints] [decimal](25, 6) NULL,
	[cBy] [int] NULL,
	[cDate] [date] NULL,
	[mBy] [int] NULL,
	[mDate] [date] NULL,
	[clBy] [int] NULL,
	[clDate] [date] NULL,
	[PerPointValue] [numeric](25, 6) NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_RedemptionPointsHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_RedemptionPointsHeader] ON [dbo].[tblRedemptionPointsHeader]
(
	[RedeemID] ASC,
	[DocDate] ASC,
	[CustomerID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblReportAutolist]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblReportAutolist](
	[RID] [int] NULL,
	[ParamId] [int] NULL,
	[AutoListKey] [nvarchar](255) NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_ReportAutolist]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_ReportAutolist] ON [dbo].[tblReportAutolist]
(
	[RID] ASC,
	[ParamId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblReportFooterFormat]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblReportFooterFormat](
	[ReportId] [int] NULL,
	[ColumnId] [int] NULL,
	[ColumnWidth] [int] NULL,
	[IsHiden] [int] NULL,
	[DataType] [int] NULL,
	[Total] [int] NULL,
	[ColumnName] [nvarchar](255) NULL,
	[IsTotal] [int] NULL,
	[OriginalColumnName] [nvarchar](255) NULL,
	[DisplayColumnID] [int] NULL,
	[PrintColName] [nvarchar](255) NULL,
	[PrintColWidth] [int] NULL,
	[isPrint] [int] NULL,
	[headerFooter] [int] NULL,
	[Alignment] [int] NULL,
	[PrintColumnID] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_ReportFooterFormat]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_ReportFooterFormat] ON [dbo].[tblReportFooterFormat]
(
	[ReportId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblReportHeaderFormat]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblReportHeaderFormat](
	[ReportId] [int] NOT NULL,
	[ColumnId] [int] NOT NULL,
	[ColumnWidth] [int] NOT NULL,
	[IsHiden] [int] NULL,
	[DataType] [int] NULL,
	[Total] [int] NULL,
	[ColumnName] [nvarchar](255) NULL,
	[IsTotal] [int] NULL,
	[OriginalColumnName] [nvarchar](255) NULL,
	[DisplayColumnID] [int] NULL,
	[PrintColName] [nvarchar](255) NULL,
	[PrintColWidth] [int] NULL,
	[isPrint] [int] NULL,
	[headerFooter] [int] NULL,
	[Alignment] [int] NULL,
	[PrintColumnID] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_ReportHeaderFormat]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_ReportHeaderFormat] ON [dbo].[tblReportHeaderFormat]
(
	[ReportId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblReportKeyPressValidation]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblReportKeyPressValidation](
	[ID] [int] NULL,
	[KeyPressName] [nvarchar](255) NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblReportPrintConfigDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblReportPrintConfigDetail](
	[HeaderID] [int] NULL,
	[ColumnName] [nvarchar](255) NULL,
	[Width] [int] NULL,
	[Alignment] [nvarchar](255) NULL,
	[Bold] [int] NULL,
	[Italic] [int] NULL,
	[Underline] [int] NULL,
	[Everypage] [int] NULL,
	[division] [nvarchar](255) NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblReportPrintConfigHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblReportPrintConfigHeader](
	[ReportID] [int] NULL,
	[PrintMode] [int] NULL,
	[PaperType] [nvarchar](255) NULL,
	[PaperSizeType] [nvarchar](255) NULL,
	[Width] [decimal](25, 6) NULL,
	[Height] [decimal](25, 6) NULL,
	[ContinuesPaper] [int] NULL,
	[ItemPerPage] [int] NULL,
	[LineFeed] [int] NULL,
	[IncludeCut] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_ReportPrintConfigHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_ReportPrintConfigHeader] ON [dbo].[tblReportPrintConfigHeader]
(
	[ReportID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblReportViewer]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblReportViewer](
	[ReportId] [int] NULL,
	[ReportName] [nvarchar](255) NOT NULL,
	[ParentId] [int] NULL,
	[Active] [smallint] NOT NULL,
	[MenuID] [int] NULL,
	[RepDescription] [nvarchar](max) NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Index [IX_ReportViewer]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_ReportViewer] ON [dbo].[tblReportViewer]
(
	[ReportId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblReprintBarcodeDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblReprintBarcodeDetail](
	[RPBId] [int] NOT NULL,
	[ProdID] [int] NOT NULL,
	[BatchID] [int] NULL,
	[Qty] [decimal](25, 6) NULL,
	[RessionId] [int] NULL,
	[Price] [decimal](25, 6) NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_ReprintBarcodeDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_ReprintBarcodeDetail] ON [dbo].[tblReprintBarcodeDetail]
(
	[RPBId] ASC,
	[ProdID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblReprintBarcodeHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblReprintBarcodeHeader](
	[RPBId] [int] IDENTITY(1,1) NOT NULL,
	[Date] [date] NOT NULL,
	[DocIdentID] [int] NULL,
	[DocID] [nvarchar](50) NOT NULL,
	[DocValue] [int] NOT NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_ReprintBarcodeHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_ReprintBarcodeHeader] ON [dbo].[tblReprintBarcodeHeader]
(
	[RPBId] ASC,
	[Date] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblSalesmanGroupMapProductGroup]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblSalesmanGroupMapProductGroup](
	[SalesmanGroupID] [int] NOT NULL,
	[ProductGroupID] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_SalesmanGroupMapProductGroup]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_SalesmanGroupMapProductGroup] ON [dbo].[tblSalesmanGroupMapProductGroup]
(
	[SalesmanGroupID] ASC,
	[ProductGroupID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblScheduleFeedBacks]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblScheduleFeedBacks](
	[ScheduleID] [int] IDENTITY(1,1) NOT NULL,
	[ScheduleDate] [date] NULL,
	[ScheduleTime] [nvarchar](25) NULL,
	[GivenBy] [nvarchar](255) NULL,
	[SelectedAction] [int] NULL,
	[Narration] [nvarchar](max) NULL,
	[IsFeedBack] [int] NULL,
	[FeedBack] [nvarchar](max) NULL,
	[CustID] [int] NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[OrderID] [int] NULL,
	[Latitude] [nvarchar](255) NULL,
	[Longtitude] [nvarchar](255) NULL,
	[TranStartTime] [datetime] NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Index [IX_ScheduleFeedBacks]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_ScheduleFeedBacks] ON [dbo].[tblScheduleFeedBacks]
(
	[ScheduleID] ASC,
	[ScheduleDate] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblsecretQuestion]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblsecretQuestion](
	[secretId] [int] IDENTITY(1,1) NOT NULL,
	[secretquestion] [nvarchar](255) NULL,
	[Active] [int] NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_secretQuestion]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_secretQuestion] ON [dbo].[tblsecretQuestion]
(
	[secretId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblSettlementDetailforCoupon]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblSettlementDetailforCoupon](
	[STMID] [int] NULL,
	[DID] [int] NULL,
	[DenoID] [int] NULL,
	[StlCount] [int] NULL,
	[ActualCount] [int] NULL,
	[TrnDocPrefix] [int] NULL,
	[Status] [int] NULL,
	[TransType] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblSettlementHeaderWithDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblSettlementHeaderWithDetail](
	[STMID] [int] IDENTITY(1,1) NOT NULL,
	[DocDate] [date] NULL,
	[DocID] [nvarchar](255) NULL,
	[DocPrefix] [int] NULL,
	[DocValue] [int] NULL,
	[BankAccID] [int] NULL,
	[CollorPay] [int] NULL,
	[TotalAmount] [decimal](25, 6) NULL,
	[CCCommPern] [decimal](25, 6) NULL,
	[CCCommAmt] [decimal](25, 6) NULL,
	[STPern] [decimal](25, 6) NULL,
	[STAmt] [decimal](25, 6) NULL,
	[TotalNetAmount] [decimal](25, 6) NULL,
	[cBy] [int] NULL,
	[cDate] [date] NULL,
	[mBy] [int] NULL,
	[mDate] [date] NULL,
	[clBy] [int] NULL,
	[clDate] [date] NULL,
	[CollorPayIdentIDs] [nvarchar](max) NULL,
	[Status] [int] NULL,
	[VisaorCoupon] [int] NULL,
	[PaymentModeID] [int] NULL,
	[ChequeNo] [nvarchar](50) NULL,
	[BankName] [nvarchar](255) NULL,
	[BranchName] [nvarchar](255) NULL,
	[IFSCCode] [nvarchar](100) NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Index [IX_SettlementHeaderWithDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_SettlementHeaderWithDetail] ON [dbo].[tblSettlementHeaderWithDetail]
(
	[STMID] ASC,
	[DocDate] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblShortCutKeys]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblShortCutKeys](
	[SCID] [int] NULL,
	[ShortKeys] [nvarchar](255) NULL,
	[Forms] [nvarchar](255) NULL,
	[Description] [nvarchar](255) NULL,
	[Active] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_ShortCutKeys]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_ShortCutKeys] ON [dbo].[tblShortCutKeys]
(
	[SCID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblSMSSendTranactions]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblSMSSendTranactions](
	[DocID] [int] NULL,
	[TransName] [nvarchar](100) NULL,
	[PrintYesNo] [int] NULL,
	[CreateYesNo] [int] NULL,
	[ModifyYesNo] [int] NULL,
	[CancelYesNo] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_SMSSendTranactions]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_SMSSendTranactions] ON [dbo].[tblSMSSendTranactions]
(
	[DocID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblSMSSendTranactionsDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblSMSSendTranactionsDetail](
	[DocID] [int] NULL,
	[PaymentMode] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_SMSSendTranactionsDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_SMSSendTranactionsDetail] ON [dbo].[tblSMSSendTranactionsDetail]
(
	[DocID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblStatus]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblStatus](
	[Status] [int] NULL,
	[Description] [nvarchar](255) NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblStkTranInOutDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblStkTranInOutDetail](
	[StkDtlID] [int] NULL,
	[InventoryID] [int] NULL,
	[ProdID] [int] NULL,
	[PurPrice] [decimal](25, 6) NULL,
	[Qty] [decimal](25, 6) NULL,
	[OrgPurPrice] [decimal](25, 6) NULL,
	[NetAmt] [decimal](25, 6) NULL,
	[QtyType] [int] NULL,
	[MRP] [decimal](25, 6) NULL,
	[Serial] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_StkTranInOutDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_StkTranInOutDetail] ON [dbo].[tblStkTranInOutDetail]
(
	[StkDtlID] ASC,
	[InventoryID] ASC,
	[ProdID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblStkTranInOutHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblStkTranInOutHeader](
	[StkID] [int] IDENTITY(1,1) NOT NULL,
	[StkDate] [date] NULL,
	[DocID] [nvarchar](255) NULL,
	[DocPrefix] [int] NULL,
	[DocValue] [int] NULL,
	[BranchID] [int] NULL,
	[RefNo] [nvarchar](255) NULL,
	[TotalQty] [decimal](25, 6) NULL,
	[NetAmt] [decimal](25, 6) NULL,
	[CBy] [int] NULL,
	[Cdate] [datetime] NULL,
	[MBy] [int] NULL,
	[Mdate] [datetime] NULL,
	[Status] [int] NULL,
	[UDFID] [int] NULL,
	[UDFDocID] [nvarchar](255) NULL,
	[UDFDocPrefix] [nvarchar](255) NULL,
	[UDFDocValue] [int] NULL,
	[TransType] [tinyint] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_StkTranInOutHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_StkTranInOutHeader] ON [dbo].[tblStkTranInOutHeader]
(
	[StkID] ASC,
	[StkDate] ASC,
	[BranchID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblThemeNames]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblThemeNames](
	[ThemeID] [int] NULL,
	[ThemeName] [nvarchar](255) NULL,
	[Active] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_ThemeNames]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_ThemeNames] ON [dbo].[tblThemeNames]
(
	[ThemeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTodayRoutes]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTodayRoutes](
	[UserID] [int] NULL,
	[BeatID] [int] NULL,
	[SalesmanID] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTran_Sale_Bill_PaymentDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTran_Sale_Bill_PaymentDetail](
	[TransId] [int] NOT NULL,
	[InvId] [int] NULL,
	[PayModeId] [int] NULL,
	[Acc_OR_PaytermId] [int] NULL,
	[ChequeNo] [nvarchar](25) NULL,
	[Cheque_OR_DDNumber_OR_NEFTId] [nvarchar](255) NULL,
	[PMDate] [nvarchar](255) NULL,
	[PayAt] [nvarchar](255) NULL,
	[IfscCode] [nvarchar](255) NULL,
	[Bank] [nvarchar](255) NULL,
	[Branch] [nvarchar](255) NULL,
	[Amt] [decimal](25, 6) NULL,
	[SerialNo] [int] NULL,
	[RecdAmt] [decimal](25, 6) NULL,
	[VisaPer] [decimal](25, 6) NULL,
	[VisaAmt] [decimal](25, 6) NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_Tran_Sale_Bill_PaymentDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_Tran_Sale_Bill_PaymentDetail] ON [dbo].[tblTran_Sale_Bill_PaymentDetail]
(
	[TransId] ASC,
	[InvId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTranAssetRegister]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTranAssetRegister](
	[AssetId] [int] IDENTITY(1,1) NOT NULL,
	[TranAssetDate] [date] NULL,
	[AssetName] [int] NOT NULL,
	[Depreciation] [decimal](25, 6) NULL,
	[BillDate] [date] NULL,
	[BillNo] [nvarchar](255) NULL,
	[BillAmt] [decimal](25, 6) NULL,
	[PartyName] [int] NULL,
	[InsurenceDate] [date] NULL,
	[RenewalDate] [date] NULL,
	[RemainderDate] [date] NULL,
	[DepreciationAmt] [decimal](25, 6) NULL,
	[ClosingValue] [decimal](25, 6) NULL,
	[VoucherId] [int] NULL,
	[CBy] [int] NULL,
	[CDate] [date] NULL,
	[MBy] [int] NULL,
	[MDate] [date] NULL,
	[HSNCode] [nvarchar](15) NULL,
	[TaxTypeID] [int] NULL,
	[TaxID] [int] NULL,
	[TaxPern] [decimal](25, 6) NULL,
	[GrossAmt] [decimal](25, 6) NULL,
	[TaxAmt] [decimal](25, 6) NULL,
 CONSTRAINT [PK_tblTranAssetRegister_AssetName] PRIMARY KEY NONCLUSTERED 
(
	[AssetName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranAssetRegister]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TranAssetRegister] ON [dbo].[tblTranAssetRegister]
(
	[AssetId] ASC,
	[AssetName] ASC,
	[TranAssetDate] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTranAutomaticIndentDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTranAutomaticIndentDetail](
	[AiID] [int] NULL,
	[ProdID] [int] NULL,
	[UomGroupID] [int] NULL,
	[UomID] [int] NULL,
	[PurchasePrice] [decimal](25, 6) NULL,
	[AvlQty] [decimal](25, 6) NULL,
	[MOH] [int] NULL,
	[MOQ] [int] NULL,
	[AutomaticIndent] [int] NULL,
	[Serial] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranAutomaticIndentDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TranAutomaticIndentDetail] ON [dbo].[tblTranAutomaticIndentDetail]
(
	[AiID] ASC,
	[ProdID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTranAutomaticIndentHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTranAutomaticIndentHeader](
	[AiID] [int] IDENTITY(1,1) NOT NULL,
	[AiDate] [date] NOT NULL,
	[DocId] [nvarchar](255) NOT NULL,
	[DocPrefix] [int] NOT NULL,
	[DocValue] [int] NOT NULL,
	[VendorID] [int] NOT NULL,
	[RefNo] [nvarchar](255) NULL,
	[PoID] [int] NULL,
	[Cby] [int] NULL,
	[Cdate] [datetime] NULL,
	[Mby] [int] NULL,
	[Mdate] [datetime] NULL,
	[status] [int] NULL,
	[UDFId] [int] NULL,
	[UDFDocID] [nvarchar](10) NULL,
	[UDFDocPrefix] [nvarchar](10) NULL,
	[UDFDOcValue] [int] NULL,
	[ClBy] [int] NULL,
	[ClDate] [datetime] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranAutomaticIndentHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TranAutomaticIndentHeader] ON [dbo].[tblTranAutomaticIndentHeader]
(
	[AiID] ASC,
	[AiDate] ASC,
	[VendorID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTranBillDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTranBillDetail](
	[BillID] [int] NOT NULL,
	[InventoryId] [int] NULL,
	[ProdID] [int] NULL,
	[UomID] [int] NULL,
	[UomGroupID] [int] NULL,
	[BatchNo] [nvarchar](255) NULL,
	[PKD] [date] NULL,
	[Expiry] [date] NULL,
	[UomQty] [decimal](25, 6) NULL,
	[UomFreeQty] [decimal](25, 6) NULL,
	[UomDamageQty] [decimal](25, 6) NULL,
	[UomPurchasePrice] [decimal](25, 6) NOT NULL,
	[UomSalePrice] [decimal](25, 6) NULL,
	[UomECP] [decimal](25, 6) NULL,
	[UomMRP] [decimal](25, 6) NULL,
	[UomSPLPrice] [decimal](25, 6) NULL,
	[PurchasePrice] [decimal](25, 6) NULL,
	[SalePrice] [decimal](25, 6) NULL,
	[ECP] [decimal](25, 6) NULL,
	[MRP] [decimal](25, 6) NULL,
	[SPLPrice] [decimal](25, 6) NULL,
	[TaxID] [int] NULL,
	[TaxTypeId] [int] NULL,
	[TaxPercentage] [decimal](25, 6) NULL,
	[GoodsAmt] [decimal](25, 6) NULL,
	[ProdDisc] [decimal](25, 6) NULL,
	[TradeDiscAmt] [decimal](25, 6) NULL,
	[AddnlDiscAmt] [decimal](25, 6) NULL,
	[GrossAmt] [decimal](25, 6) NULL,
	[TaxAmt] [decimal](25, 6) NULL,
	[NetAmt] [decimal](25, 6) NULL,
	[Serial] [int] NULL,
	[AdjQty] [decimal](25, 6) NULL,
	[AdjFreeQty] [decimal](25, 6) NULL,
	[AdjDmgQty] [decimal](25, 6) NULL,
	[ReasonId] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranBillDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TranBillDetail] ON [dbo].[tblTranBillDetail]
(
	[BillID] ASC,
	[ProdID] ASC,
	[InventoryId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTranBillHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTranBillHeader](
	[BillID] [int] IDENTITY(1,1) NOT NULL,
	[BillDate] [date] NOT NULL,
	[DocID] [nvarchar](255) NOT NULL,
	[DocPrefix] [int] NOT NULL,
	[DocValue] [int] NOT NULL,
	[GRNID] [nvarchar](255) NULL,
	[VendorID] [int] NOT NULL,
	[RefNo] [nvarchar](255) NULL,
	[ProdGroupID] [int] NULL,
	[TaxTypeID] [int] NOT NULL,
	[PaymentModeId] [int] NULL,
	[PaymentTermID] [int] NULL,
	[PaymentDate] [date] NULL,
	[VehicleNo] [nvarchar](255) NULL,
	[BG] [nvarchar](255) NULL,
	[MOD] [nvarchar](255) NULL,
	[Frieght] [decimal](25, 6) NULL,
	[Octroi] [nvarchar](50) NULL,
	[OctroiAmt] [decimal](25, 6) NULL,
	[OtherCharge] [decimal](25, 6) NULL,
	[OtherChargeAmt] [decimal](25, 6) NULL,
	[TradeDisc] [decimal](25, 6) NULL,
	[AddnlDisc] [decimal](25, 6) NULL,
	[TotalProdDiscAmt] [decimal](25, 6) NULL,
	[TotalTradeDiscAmt] [decimal](25, 6) NULL,
	[TotalAddnlDiscAmt] [decimal](25, 6) NULL,
	[WriteOffAmt] [decimal](25, 6) NULL,
	[RoundOffAmt] [decimal](25, 6) NULL,
	[TotalGrossAmt] [decimal](25, 6) NULL,
	[TotalTaxAmt] [decimal](25, 6) NULL,
	[TotalNetAmt] [decimal](25, 6) NOT NULL,
	[Balance] [decimal](25, 6) NULL,
	[PymtId] [int] NULL,
	[Status] [int] NOT NULL,
	[OrgId] [int] NULL,
	[UDFId] [int] NULL,
	[UDFDocId] [nvarchar](255) NULL,
	[UDFDocPrefix] [nvarchar](255) NULL,
	[UDFDocValue] [int] NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
	[ClBy] [int] NULL,
	[ClDate] [datetime] NULL,
	[ReturnType] [int] NULL,
	[TransactionType] [int] NULL,
	[DateBill] [date] NULL,
	[PortalDate] [date] NULL,
	[TCSTaxPern] [decimal](25, 6) NULL,
	[TCSTaxAmt] [decimal](25, 6) NULL,
	[TDSAmount] [decimal](25, 6) NULL,
	[IRN] [nvarchar](max) NULL,
	[AckNo] [nvarchar](max) NULL,
	[AckDate] [datetime] NULL,
	[AckStatus] [nvarchar](max) NULL,
	[SignedQRCode] [nvarchar](max) NULL,
	[EWBNo] [nvarchar](max) NULL,
	[Distance] [nvarchar](50) NULL,
	[TransMode] [nvarchar](100) NULL,
	[VehicleType] [nvarchar](100) NULL,
	[TransportID] [nvarchar](100) NULL,
	[TransportName] [nvarchar](255) NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Index [IX_TranBillHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TranBillHeader] ON [dbo].[tblTranBillHeader]
(
	[BillID] ASC,
	[BillDate] ASC,
	[VendorID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTranChequeDeposit]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTranChequeDeposit](
	[DepositID] [int] IDENTITY(1,1) NOT NULL,
	[DocID] [nvarchar](30) NOT NULL,
	[DocPrefix] [int] NOT NULL,
	[DocValue] [int] NOT NULL,
	[DocDate] [date] NOT NULL,
	[DepositAccountId] [int] NOT NULL,
	[SalesManId] [int] NULL,
	[CollId] [int] NULL,
	[Status] [int] NOT NULL,
	[ClearanceDate] [date] NULL,
	[UDFId] [int] NULL,
	[UDFDocId] [nvarchar](255) NULL,
	[UDFDocPrefix] [nvarchar](255) NULL,
	[UDFDocValue] [int] NULL,
	[DepositRefId] [int] NULL,
	[ChaqueVoucherId] [int] NULL,
	[ChargesVoucherId] [int] NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[ClBy] [int] NULL,
	[ClDate] [datetime] NULL,
	[identPrint] [int] NULL,
	[BounceDate] [date] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranChequeDeposit]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TranChequeDeposit] ON [dbo].[tblTranChequeDeposit]
(
	[DepositID] ASC,
	[DocDate] ASC,
	[DepositAccountId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTranCollectionDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTranCollectionDetail](
	[ColDetailID] [int] IDENTITY(1,1) NOT NULL,
	[ColID] [int] NOT NULL,
	[DocPrefix] [int] NOT NULL,
	[DocValue] [int] NOT NULL,
	[DocID] [int] NOT NULL,
	[Date] [date] NOT NULL,
	[ColValue] [decimal](25, 6) NOT NULL,
	[AdjAmt] [decimal](25, 6) NOT NULL,
	[DiscPercentage] [nvarchar](50) NOT NULL,
	[DiscAmt] [decimal](25, 6) NOT NULL,
	[FullyAdj] [int] NOT NULL,
	[FullyAdjAmt] [decimal](25, 6) NOT NULL,
	[TotalAmtAdj] [decimal](25, 6) NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranCollectionDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TranCollectionDetail] ON [dbo].[tblTranCollectionDetail]
(
	[ColID] ASC,
	[DocID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTranCollectionHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTranCollectionHeader](
	[ColID] [int] IDENTITY(1,1) NOT NULL,
	[ColDate] [date] NOT NULL,
	[DocPrefix] [int] NOT NULL,
	[DocID] [nvarchar](50) NOT NULL,
	[DocValue] [int] NOT NULL,
	[COLLType] [int] NULL,
	[ColDocRefNo] [nvarchar](255) NULL,
	[AccID] [int] NULL,
	[ColAmt] [decimal](25, 6) NOT NULL,
	[Balance] [decimal](25, 6) NOT NULL,
	[ColMode] [int] NOT NULL,
	[Status] [int] NOT NULL,
	[ExpanceAcc] [int] NULL,
	[BRSDate] [date] NULL,
	[BRSStatus] [int] NULL,
	[UDFId] [int] NULL,
	[UDFDocId] [nvarchar](255) NULL,
	[UDFDocPrefix] [nvarchar](255) NULL,
	[UDFDocValue] [int] NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
	[ClBy] [int] NULL,
	[ClDate] [datetime] NULL,
	[Type] [int] NOT NULL,
	[BeatID] [int] NULL,
	[SalesManID] [int] NULL,
	[VisaPern] [decimal](25, 6) NULL,
	[VisaAmt] [decimal](25, 6) NULL,
	[BTMode] [tinyint] NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranCollectionHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TranCollectionHeader] ON [dbo].[tblTranCollectionHeader]
(
	[ColID] ASC,
	[ColDate] ASC,
	[AccID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTranContra]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTranContra](
	[ContraID] [int] IDENTITY(1,1) NOT NULL,
	[DocID] [nvarchar](255) NULL,
	[DocPrefix] [int] NULL,
	[DocValue] [int] NULL,
	[DocDate] [date] NULL,
	[TypeId] [int] NULL,
	[ModeId] [int] NULL,
	[SalesManId] [int] NULL,
	[Amount] [decimal](25, 6) NULL,
	[Balance] [decimal](25, 6) NULL,
	[RefernceNo] [nvarchar](255) NULL,
	[AIAccountID] [int] NULL,
	[AIDate] [date] NULL,
	[WDSlipNo] [nvarchar](50) NULL,
	[ChequeNo] [int] NULL,
	[ChequeNumberWithRef] [nvarchar](255) NULL,
	[TAAccountID] [int] NULL,
	[Narration] [nvarchar](255) NULL,
	[UDFId] [int] NULL,
	[UDFDocId] [nvarchar](255) NULL,
	[UDFDocPrefix] [nvarchar](255) NULL,
	[UDFDocValue] [int] NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
	[ClBy] [int] NULL,
	[ClDate] [datetime] NULL,
	[Status] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranContra]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TranContra] ON [dbo].[tblTranContra]
(
	[ContraID] ASC,
	[DocDate] ASC,
	[AIAccountID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTranDispatchDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTranDispatchDetail](
	[Ident] [int] IDENTITY(1,1) NOT NULL,
	[DispatchId] [int] NOT NULL,
	[InventoryId] [int] NULL,
	[AdjustQty] [decimal](25, 6) NULL,
	[ProdId] [int] NOT NULL,
	[UomGroupId] [int] NULL,
	[BaseUomPrice] [decimal](25, 6) NULL,
	[UomId] [int] NULL,
	[UomQty] [decimal](25, 6) NULL,
	[UomPrice] [decimal](25, 6) NULL,
	[GrossAmt] [decimal](25, 6) NULL,
	[TaxId] [int] NULL,
	[TaxValue] [decimal](25, 6) NULL,
	[TaxAmt] [decimal](25, 6) NULL,
	[NetAmt] [decimal](25, 6) NULL,
	[Serial] [int] NULL,
	[ProdSerial] [nvarchar](255) NULL,
	[QtyType] [int] NULL,
	[DetailMRP] [decimal](25, 6) NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranDispatchDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TranDispatchDetail] ON [dbo].[tblTranDispatchDetail]
(
	[DispatchId] ASC,
	[ProdId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTranDispatchHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTranDispatchHeader](
	[DispatchID] [int] IDENTITY(1,1) NOT NULL,
	[DocDate] [date] NOT NULL,
	[DocId] [nvarchar](255) NOT NULL,
	[DocPrefix] [int] NOT NULL,
	[DocValue] [int] NOT NULL,
	[CustomerID] [int] NOT NULL,
	[CustApplicablePriceId] [int] NULL,
	[RefNo] [nvarchar](255) NULL,
	[TaxTypeID] [int] NOT NULL,
	[PODate] [date] NULL,
	[PORefernce] [nvarchar](255) NULL,
	[Narration] [nvarchar](255) NULL,
	[DispatchThrow] [nvarchar](255) NULL,
	[GrossAmt] [decimal](25, 6) NULL,
	[TotalTaxAmt] [decimal](25, 6) NULL,
	[NetAmt] [decimal](25, 6) NULL,
	[Status] [int] NOT NULL,
	[Uid] [int] NOT NULL,
	[UDFId] [int] NULL,
	[UDFDocId] [nvarchar](255) NULL,
	[UDFDocPrefix] [nvarchar](255) NULL,
	[UDFDocValue] [int] NULL,
	[Cby] [int] NULL,
	[Cdate] [datetime] NULL,
	[Mby] [int] NULL,
	[Mdate] [datetime] NULL,
	[Clby] [int] NULL,
	[Cldate] [datetime] NULL,
	[InvoiceId] [int] NULL,
	[OrgDispatchID] [int] NULL,
	[BeatID] [int] NULL,
	[SalesManID] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranDispatchHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TranDispatchHeader] ON [dbo].[tblTranDispatchHeader]
(
	[DispatchID] ASC,
	[DocDate] ASC,
	[CustomerID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTranGRNDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTranGRNDetail](
	[GRNID] [int] NULL,
	[InventoryId] [int] NULL,
	[ProdID] [int] NULL,
	[UomGroupID] [int] NULL,
	[UomID] [int] NULL,
	[BatchNo] [nvarchar](255) NULL,
	[PKD] [date] NULL,
	[Expiry] [date] NULL,
	[Qty] [decimal](25, 6) NULL,
	[FreeQty] [decimal](25, 6) NULL,
	[DamageQty] [decimal](25, 6) NULL,
	[UomQty] [decimal](25, 6) NULL,
	[UomFreeQty] [decimal](25, 6) NULL,
	[UomDamageQty] [decimal](25, 6) NULL,
	[UomPurchasePrice] [decimal](25, 6) NULL,
	[UomSalePrice] [decimal](25, 6) NULL,
	[UomECP] [decimal](25, 6) NULL,
	[UomMRP] [decimal](25, 6) NULL,
	[UomSPLPrice] [decimal](25, 6) NULL,
	[PurchasePrice] [decimal](25, 6) NULL,
	[SalePrice] [decimal](25, 6) NULL,
	[ECP] [decimal](25, 6) NULL,
	[MRP] [decimal](25, 6) NULL,
	[SPLPrice] [decimal](25, 6) NULL,
	[TaxID] [int] NULL,
	[TaxPercentage] [decimal](25, 6) NULL,
	[GrossAmt] [decimal](25, 6) NULL,
	[TaxAmt] [decimal](25, 6) NULL,
	[NetAmt] [decimal](25, 6) NULL,
	[Serial] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranGRNDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TranGRNDetail] ON [dbo].[tblTranGRNDetail]
(
	[GRNID] ASC,
	[ProdID] ASC,
	[InventoryId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTranGRNHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTranGRNHeader](
	[GRNID] [int] IDENTITY(1,1) NOT NULL,
	[GRNDate] [date] NOT NULL,
	[DocId] [nvarchar](255) NOT NULL,
	[DocPrefix] [int] NOT NULL,
	[DocValue] [int] NOT NULL,
	[VendorID] [int] NOT NULL,
	[GRNRefNo] [nvarchar](255) NULL,
	[ProGroupID] [int] NULL,
	[TaxTypeID] [int] NULL,
	[PaymentModeId] [int] NULL,
	[PaymentTermID] [int] NULL,
	[PaymentDate] [nvarchar](255) NULL,
	[VehicleNo] [nvarchar](255) NULL,
	[BG] [nvarchar](255) NULL,
	[MOD] [nvarchar](255) NULL,
	[GrossAmt] [decimal](25, 6) NULL,
	[TotalTaxAmt] [decimal](25, 6) NULL,
	[NetAmt] [decimal](25, 6) NULL,
	[RoundOffAmt] [decimal](25, 6) NULL,
	[Status] [int] NOT NULL,
	[OrgId] [int] NULL,
	[IsGrnFromPo] [int] NULL,
	[UDFId] [int] NULL,
	[UDFDocId] [nvarchar](255) NULL,
	[UDFDocPrefix] [nvarchar](255) NULL,
	[UDFDocValue] [int] NULL,
	[Cby] [int] NULL,
	[Cdate] [datetime] NULL,
	[Mby] [int] NULL,
	[Mdate] [datetime] NULL,
	[Clby] [int] NULL,
	[Cldate] [datetime] NULL,
	[BillID] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranGRNHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TranGRNHeader] ON [dbo].[tblTranGRNHeader]
(
	[GRNID] ASC,
	[GRNDate] ASC,
	[VendorID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTranOrderCollection]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTranOrderCollection](
	[CollectonID] [int] NULL,
	[DocDate] [date] NULL,
	[BeatID] [int] NULL,
	[SalesManID] [int] NULL,
	[CustID] [int] NULL,
	[PaymentID] [int] NULL,
	[ChequeNo] [nvarchar](255) NULL,
	[ChequeDate] [date] NULL,
	[BankName] [varchar](255) NULL,
	[BranchName] [varchar](255) NULL,
	[IFSCcode] [nvarchar](255) NULL,
	[BankAccountNo] [nvarchar](255) NULL,
	[Amt] [decimal](25, 6) NULL,
	[WriteOff] [decimal](25, 6) NULL,
	[ReffNo] [nvarchar](255) NULL,
	[InvoiceNo] [nvarchar](255) NULL,
	[InvoiceAmt] [decimal](25, 6) NULL,
	[AdjAmt] [decimal](25, 6) NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[InvDocPrefix] [int] NULL,
	[InvBalance] [decimal](25, 6) NULL,
	[AdvCollAmt] [decimal](25, 6) NULL,
	[Status] [int] NULL,
	[Latitude] [nvarchar](255) NULL,
	[Longtitude] [nvarchar](255) NULL,
	[TranStartTime] [datetime] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranOrderCollection]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TranOrderCollection] ON [dbo].[tblTranOrderCollection]
(
	[CollectonID] ASC,
	[DocDate] ASC,
	[CustID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTranOrderPayment]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTranOrderPayment](
	[PaymentID] [int] NULL,
	[DocDate] [date] NULL,
	[VendCode] [nvarchar](255) NULL,
	[VendID] [int] NULL,
	[PayModeID] [int] NULL,
	[ChequeNo] [nvarchar](255) NULL,
	[ChequeDate] [date] NULL,
	[BankName] [varchar](255) NULL,
	[BranchName] [varchar](255) NULL,
	[IFSCcode] [nvarchar](255) NULL,
	[BankAccountNo] [nvarchar](255) NULL,
	[Amt] [decimal](25, 6) NULL,
	[WriteOff] [decimal](25, 6) NULL,
	[ReffNO] [nvarchar](255) NULL,
	[BillNo] [nvarchar](255) NULL,
	[BillAmt] [decimal](25, 6) NULL,
	[AdjAmt] [decimal](25, 6) NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[BillDocPrefix] [int] NULL,
	[BillBalance] [decimal](25, 6) NULL,
	[AdvPayAmt] [decimal](25, 6) NULL,
	[Status] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranOrderPayment]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TranOrderPayment] ON [dbo].[tblTranOrderPayment]
(
	[PaymentID] ASC,
	[DocDate] ASC,
	[VendID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTranOrderTaken]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTranOrderTaken](
	[OrderID] [int] NULL,
	[DocDate] [date] NULL,
	[BeatID] [int] NULL,
	[SalesManID] [int] NULL,
	[CustID] [int] NULL,
	[ProdID] [int] NULL,
	[Price] [decimal](25, 6) NULL,
	[Qty] [decimal](25, 6) NULL,
	[DisPern] [decimal](25, 6) NULL,
	[AdDiscPern] [decimal](25, 6) NULL,
	[TrDiscPern] [decimal](25, 6) NULL,
	[DisAmt] [decimal](25, 6) NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[Status] [int] NULL,
	[InvoiceID] [int] NULL,
	[SerialNo] [int] NULL,
	[Latitude] [nvarchar](255) NULL,
	[Longtitude] [nvarchar](255) NULL,
	[OrgPrice] [decimal](25, 6) NULL,
	[OSAmt] [decimal](25, 6) NULL,
	[OSCount] [int] NULL,
	[IsPriceChanged] [bit] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranOrderTaken]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TranOrderTaken] ON [dbo].[tblTranOrderTaken]
(
	[OrderID] ASC,
	[CustID] ASC,
	[ProdID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTranPaymentDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTranPaymentDetail](
	[PYDetailID] [int] IDENTITY(1,1) NOT NULL,
	[PYID] [int] NOT NULL,
	[DocPrefix] [int] NOT NULL,
	[DocValue] [int] NOT NULL,
	[DocID] [int] NOT NULL,
	[Date] [date] NOT NULL,
	[BillPYValue] [decimal](25, 6) NOT NULL,
	[AdjAmt] [decimal](25, 6) NOT NULL,
	[DiscPercentage] [nvarchar](50) NOT NULL,
	[DiscAmt] [decimal](25, 6) NOT NULL,
	[FullyAdj] [int] NOT NULL,
	[FullyAdjAmt] [decimal](25, 6) NOT NULL,
	[TotalAmtAdj] [decimal](25, 6) NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranPaymentDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TranPaymentDetail] ON [dbo].[tblTranPaymentDetail]
(
	[PYID] ASC,
	[DocID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTranPaymentHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTranPaymentHeader](
	[PYID] [int] IDENTITY(1,1) NOT NULL,
	[PYDate] [date] NOT NULL,
	[PYPrefix] [int] NOT NULL,
	[DocID] [nvarchar](50) NOT NULL,
	[DocValue] [int] NOT NULL,
	[PYType] [int] NULL,
	[PYDocRefNo] [nvarchar](255) NULL,
	[AccID] [int] NULL,
	[PYAmt] [decimal](25, 6) NOT NULL,
	[Balance] [decimal](25, 6) NOT NULL,
	[PYMode] [int] NOT NULL,
	[ExpanseAcc] [int] NULL,
	[Status] [int] NOT NULL,
	[UDFId] [int] NULL,
	[UDFDocId] [nvarchar](255) NULL,
	[UDFDocPrefix] [nvarchar](255) NULL,
	[UDFDocValue] [int] NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
	[ClBy] [int] NULL,
	[ClDate] [datetime] NULL,
	[Type] [int] NOT NULL,
	[VisaPern] [decimal](25, 6) NULL,
	[VisaAmt] [decimal](25, 6) NULL,
	[BTMode] [tinyint] NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranPaymentHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TranPaymentHeader] ON [dbo].[tblTranPaymentHeader]
(
	[PYID] ASC,
	[PYDate] ASC,
	[AccID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTranPRVoucher]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTranPRVoucher](
	[PRVID] [int] IDENTITY(1,1) NOT NULL,
	[DocID] [nvarchar](255) NULL,
	[DocPrefix] [int] NULL,
	[DocValue] [int] NULL,
	[DocDate] [date] NULL,
	[PartyID] [int] NULL,
	[ReferNo] [nvarchar](255) NULL,
	[FAAccountID] [int] NULL,
	[Amount] [decimal](25, 6) NULL,
	[Discount] [decimal](25, 6) NULL,
	[NetAmount] [decimal](25, 6) NOT NULL,
	[Balance] [decimal](25, 6) NULL,
	[Narration] [nvarchar](255) NULL,
	[UDFId] [int] NULL,
	[UDFDocId] [nvarchar](255) NULL,
	[UDFDocPrefix] [nvarchar](255) NULL,
	[UDFDocValue] [int] NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
	[ClBy] [int] NULL,
	[ClDate] [datetime] NULL,
	[Status] [int] NULL,
	[Type] [int] NULL,
	[DiscPern] [decimal](25, 6) NULL,
	[TaxTypeID] [int] NULL,
	[SACorHSNCode] [nvarchar](15) NULL,
	[GrossAmt] [decimal](25, 6) NULL,
	[TaxID] [int] NULL,
	[TaxPern] [decimal](25, 6) NULL,
	[TaxAmt] [decimal](25, 6) NULL,
	[tds_amount] [decimal](25, 6) NULL,
	[PortalDate] [date] NULL,
	[TDS_Date] [date] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranPRVoucher]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TranPRVoucher] ON [dbo].[tblTranPRVoucher]
(
	[PRVID] ASC,
	[DocDate] ASC,
	[PartyID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTranPurchaseOrder]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTranPurchaseOrder](
	[OrderID] [int] NULL,
	[DocDate] [date] NULL,
	[VendCode] [nvarchar](255) NULL,
	[VendID] [int] NULL,
	[ProdID] [int] NULL,
	[Price] [decimal](25, 6) NULL,
	[Qty] [decimal](25, 6) NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[Status] [int] NULL,
	[GRNID] [int] NULL,
	[SerialNo] [int] NULL,
	[RefNo] [nvarchar](255) NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranPurchaseOrder]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TranPurchaseOrder] ON [dbo].[tblTranPurchaseOrder]
(
	[OrderID] ASC,
	[VendID] ASC,
	[ProdID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTranRepackingDetails]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTranRepackingDetails](
	[RPD_ID] [int] IDENTITY(1,1) NOT NULL,
	[RPH_Id] [int] NULL,
	[InventoryID] [int] NULL,
	[ProdID] [int] NULL,
	[ActualQty] [decimal](25, 6) NULL,
	[ConvertionQty] [decimal](25, 6) NULL,
	[UOM_GroupID] [int] NULL,
	[UOM_ID] [int] NULL,
	[UomConvertionRate] [decimal](25, 6) NULL,
	[BaseConversion] [decimal](25, 6) NULL,
	[BatchNo] [nvarchar](255) NULL,
	[PKD_Date] [date] NULL,
	[Expiry_Date] [date] NULL,
	[Purchase_Price] [decimal](25, 6) NULL,
	[Sale_Price] [decimal](25, 6) NULL,
	[ECP_Price] [decimal](25, 6) NULL,
	[SPL_Price] [decimal](25, 6) NULL,
	[MRP_Price] [decimal](25, 6) NULL,
	[Serial] [int] NULL,
	[Prod_Serial] [nvarchar](255) NULL,
	[InvQty] [decimal](25, 6) NULL,
	[InvAdjQty] [decimal](25, 6) NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranRepackingDetails]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TranRepackingDetails] ON [dbo].[tblTranRepackingDetails]
(
	[RPH_Id] ASC,
	[InventoryID] ASC,
	[ProdID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTranRepackingHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTranRepackingHeader](
	[RPH_Id] [int] IDENTITY(1,1) NOT NULL,
	[RPH_Date] [date] NULL,
	[DocID] [nvarchar](255) NULL,
	[DocPrefix] [int] NULL,
	[DocValue] [int] NULL,
	[InventoryID] [int] NULL,
	[ProdID] [int] NULL,
	[ActualQty] [decimal](25, 6) NULL,
	[ConversionQty] [decimal](25, 6) NULL,
	[RemainingQty] [decimal](25, 6) NULL,
	[Wastage] [decimal](25, 6) NULL,
	[UomBaseConvertion] [decimal](25, 6) NULL,
	[Status] [int] NULL,
	[UDFID] [int] NULL,
	[UDFDocID] [nvarchar](255) NULL,
	[UDFDocPrefix] [nvarchar](255) NULL,
	[UDFDocValue] [int] NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [date] NULL,
	[ClBy] [int] NULL,
	[ClDate] [datetime] NULL,
	[WastageUOMID] [int] NULL,
	[UOMGrpID] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranRepackingHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TranRepackingHeader] ON [dbo].[tblTranRepackingHeader]
(
	[RPH_Id] ASC,
	[RPH_Date] ASC,
	[ProdID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTranSalesDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTranSalesDetail](
	[InvId] [int] NOT NULL,
	[InventoryId] [int] NULL,
	[AdjustQty] [decimal](25, 6) NULL,
	[ProdId] [int] NOT NULL,
	[UomGroupId] [int] NULL,
	[BaseUomPrice] [decimal](25, 6) NULL,
	[UomId] [int] NULL,
	[UomQty] [decimal](25, 6) NULL,
	[UomPrice] [decimal](25, 6) NULL,
	[GoodsAmt] [decimal](25, 6) NULL,
	[UserDisc] [decimal](25, 6) NULL,
	[ProdDisc] [decimal](25, 6) NULL,
	[TradeDisc] [decimal](25, 6) NULL,
	[AddnlDisc] [decimal](25, 6) NULL,
	[GrossAmt] [decimal](25, 6) NULL,
	[TaxId] [int] NULL,
	[TaxValue] [decimal](25, 6) NULL,
	[TaxAmt] [decimal](25, 6) NULL,
	[NetAmt] [decimal](25, 6) NULL,
	[Serial] [int] NULL,
	[ProdSerial] [nvarchar](255) NULL,
	[QtyType] [int] NULL,
	[ReasonId] [int] NULL,
	[Ident] [int] IDENTITY(1,1) NOT NULL,
	[DetailMRP] [decimal](25, 6) NULL,
	[ProdDiscAmt] [decimal](25, 6) NULL,
	[UserDiscAmt] [decimal](25, 6) NULL,
	[TradeDiscPern] [decimal](25, 6) NULL,
	[AddnlDiscPern] [decimal](25, 6) NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranSalesDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TranSalesDetail] ON [dbo].[tblTranSalesDetail]
(
	[InvId] ASC,
	[ProdId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTranSalesHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTranSalesHeader](
	[InvId] [int] IDENTITY(1,1) NOT NULL,
	[InvDate] [date] NOT NULL,
	[InvTime] [varchar](15) NULL,
	[DocPrefix] [int] NOT NULL,
	[DocId] [nvarchar](255) NOT NULL,
	[DocValue] [int] NOT NULL,
	[BeetId] [int] NULL,
	[SalesManId] [int] NULL,
	[CustId] [int] NOT NULL,
	[CustApplicablePriceId] [int] NULL,
	[TaxTypeId] [int] NOT NULL,
	[PaymentModeId] [int] NULL,
	[CreditTermId] [int] NULL,
	[CreditDate] [date] NULL,
	[ProdGroupId] [int] NULL,
	[DocRef] [nvarchar](255) NULL,
	[TradeDisc] [decimal](25, 6) NULL,
	[TotalTradeDiscAmt] [decimal](25, 6) NULL,
	[AdditionalDisc] [decimal](25, 6) NULL,
	[AdditionalDiscAmt] [decimal](25, 6) NULL,
	[Frieght] [decimal](25, 6) NULL,
	[Octroi] [nvarchar](20) NULL,
	[OctroiAmt] [decimal](25, 6) NULL,
	[OtherCharge] [decimal](25, 6) NULL,
	[OtherChargeAmt] [decimal](25, 6) NULL,
	[RoundOfAmt] [decimal](25, 6) NULL,
	[CreditNoteAdjAmt] [decimal](25, 6) NULL,
	[TotalUserDiscAmt] [decimal](25, 6) NULL,
	[TotalProdDiscAmt] [decimal](25, 6) NULL,
	[GrossAmt] [decimal](25, 6) NULL,
	[TotalTaxAmt] [decimal](25, 6) NULL,
	[TotalDiscountAmt] [decimal](25, 6) NULL,
	[NetAmt] [decimal](25, 6) NOT NULL,
	[RecievedAmt] [decimal](25, 6) NULL,
	[Balance] [decimal](25, 6) NULL,
	[Status] [int] NOT NULL,
	[ColId] [int] NULL,
	[OrgId] [int] NULL,
	[UDFId] [int] NULL,
	[UDFDocId] [nvarchar](255) NULL,
	[UDFDocPrefix] [nvarchar](255) NULL,
	[UDFDocValue] [int] NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
	[ClBy] [int] NULL,
	[ClDate] [datetime] NULL,
	[TransactionType] [smallint] NULL,
	[ReturnsTransType] [int] NULL,
	[ReturnType] [int] NULL,
	[PortalDate] [date] NULL,
	[OrgInvID] [int] NULL,
	[TCSTaxPern] [decimal](25, 6) NULL,
	[TCSTaxAmt] [decimal](25, 6) NULL,
	[IRN] [nvarchar](max) NULL,
	[AckNo] [nvarchar](max) NULL,
	[AckDate] [datetime] NULL,
	[AckStatus] [nvarchar](max) NULL,
	[SignedQRCode] [nvarchar](max) NULL,
	[EWBNo] [nvarchar](max) NULL,
	[TDSAmount] [decimal](25, 6) NULL,
	[VehicleNo] [int] NULL,
	[Distance] [smallint] NULL,
	[TransMode] [nvarchar](100) NULL,
	[VehicleType] [nvarchar](100) NULL,
	[TransportID] [nvarchar](100) NULL,
	[TransportName] [nvarchar](255) NULL,
 CONSTRAINT [PK_tblTranSalesHeader] PRIMARY KEY NONCLUSTERED 
(
	[InvId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Index [IX_TranSalesHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TranSalesHeader] ON [dbo].[tblTranSalesHeader]
(
	[InvId] ASC,
	[InvDate] ASC,
	[CustId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTranServiceDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTranServiceDetail](
	[ServiceID] [int] NULL,
	[ServiceMastID] [int] NULL,
	[Description] [nvarchar](255) NULL,
	[BasePrice] [decimal](25, 6) NULL,
	[IncluPrice] [decimal](25, 6) NULL,
	[Qty] [decimal](25, 6) NULL,
	[GoodsAmt] [decimal](25, 6) NULL,
	[GrossAmt] [decimal](25, 6) NULL,
	[TaxID] [int] NULL,
	[TaxPern] [decimal](25, 6) NULL,
	[TaxAmt] [decimal](25, 6) NULL,
	[NetAmt] [decimal](25, 6) NULL,
	[Serial] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranServiceDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TranServiceDetail] ON [dbo].[tblTranServiceDetail]
(
	[ServiceID] ASC,
	[ServiceMastID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTranServiceHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTranServiceHeader](
	[ServiceID] [int] IDENTITY(1,1) NOT NULL,
	[ServiceDate] [date] NULL,
	[DocID] [nvarchar](255) NULL,
	[DocPrefix] [int] NULL,
	[DocValue] [int] NULL,
	[PartyID] [int] NULL,
	[RefNo] [nvarchar](255) NULL,
	[TaxTypeID] [int] NULL,
	[PaymentModeID] [int] NULL,
	[CreditTermID] [int] NULL,
	[CreditDate] [date] NULL,
	[TotGoodsAmt] [decimal](25, 6) NULL,
	[TotGrossAmt] [decimal](25, 6) NULL,
	[TotTaxAmt] [decimal](25, 6) NULL,
	[TotNetAmt] [decimal](25, 6) NULL,
	[Balance] [decimal](25, 6) NULL,
	[Status] [int] NULL,
	[UDNID] [int] NULL,
	[UDNDocID] [nvarchar](255) NULL,
	[UDNDocPrefix] [nvarchar](255) NULL,
	[UDNDocValue] [int] NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
	[ClBy] [int] NULL,
	[ClDate] [datetime] NULL,
	[Narration] [nvarchar](255) NULL,
	[Remark1] [nvarchar](255) NULL,
	[Remark2] [nvarchar](255) NULL,
	[TransType] [int] NULL,
	[TDSAmount] [decimal](25, 6) NULL,
	[RoundOff] [decimal](25, 6) NULL,
	[PortalDate] [date] NULL,
	[LocationID] [int] NULL,
	[TDS_Date] [date] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranServiceHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TranServiceHeader] ON [dbo].[tblTranServiceHeader]
(
	[ServiceID] ASC,
	[ServiceDate] ASC,
	[PartyID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTransGSTInfo]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTransGSTInfo](
	[TransID] [int] NULL,
	[TransIdentID] [int] NULL,
	[ProdID] [int] NULL,
	[TaxID] [int] NULL,
	[TaxTypeID] [int] NULL,
	[TaxCompID] [int] NULL,
	[TaxCompPern] [decimal](25, 6) NULL,
	[TaxValue] [decimal](25, 6) NULL,
	[Serial] [int] NULL,
	[GrossAmt] [decimal](25, 6) NULL,
	[GSTTaxTypeID] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_TransGSTInfo]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TransGSTInfo] ON [dbo].[tblTransGSTInfo]
(
	[TransID] ASC,
	[TransIdentID] ASC,
	[ProdID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTransImageStore]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTransImageStore](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[DocPrefix] [int] NULL,
	[TransID] [int] NULL,
	[DocValue] [nvarchar](255) NULL,
	[ImageSource] [image] NULL,
	[CBy] [int] NULL,
	[Cdate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
	[SourceType] [int] NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTransName]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTransName](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[TransName] [nvarchar](255) NOT NULL,
	[Header] [nvarchar](255) NULL,
	[Body] [nvarchar](255) NULL,
	[Active] [int] NOT NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL,
	[SpecialField] [nvarchar](255) NULL,
	[MenuID] [int] NULL,
	[DocID] [int] NULL,
 CONSTRAINT [PK_tblTransName] PRIMARY KEY NONCLUSTERED 
(
	[TransName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_TransName]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TransName] ON [dbo].[tblTransName]
(
	[Id] ASC,
	[TransName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTransSaleAdjDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTransSaleAdjDetail](
	[InvId] [int] NULL,
	[NoteId] [int] NULL,
	[DocPrefix] [int] NULL,
	[DocValue] [int] NULL,
	[Balance] [decimal](25, 6) NULL,
	[DocDate] [date] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_TransSaleAdjDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TransSaleAdjDetail] ON [dbo].[tblTransSaleAdjDetail]
(
	[InvId] ASC,
	[NoteId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTransTDSInfo]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTransTDSInfo](
	[transID] [int] NULL,
	[transIdentID] [int] NULL,
	[grossAmt] [decimal](25, 6) NULL,
	[tdsId] [int] NULL,
	[tdsPern] [decimal](25, 6) NULL,
	[tdsAmt] [decimal](25, 5) NULL,
	[docNo] [nvarchar](255) NULL,
	[docDate] [date] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_TransTDSInfo]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TransTDSInfo] ON [dbo].[tblTransTDSInfo]
(
	[transID] ASC,
	[transIdentID] ASC,
	[tdsId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTransVariantType]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTransVariantType](
	[VariaID] [int] NULL,
	[VariantName] [nvarchar](255) NULL,
	[MainForm] [nvarchar](255) NULL,
	[Active] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_TransVariantType]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TransVariantType] ON [dbo].[tblTransVariantType]
(
	[VariaID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTranTableDetails]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTranTableDetails](
	[PrintID] [int] NOT NULL,
	[TransName] [nvarchar](255) NOT NULL,
	[Header] [nvarchar](255) NULL,
	[Body] [nvarchar](255) NULL,
	[Active] [int] NOT NULL,
	[DocID] [int] NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblTranWebSalesReturn]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblTranWebSalesReturn](
	[SRID] [int] NULL,
	[DocDate] [date] NULL,
	[BeatID] [int] NULL,
	[SalesManID] [int] NULL,
	[CustID] [int] NULL,
	[ProdID] [int] NULL,
	[Price] [decimal](25, 6) NULL,
	[Qty] [decimal](25, 6) NULL,
	[DisPern] [decimal](25, 6) NULL,
	[AddlnDiscPern] [decimal](25, 6) NULL,
	[TRDiscPern] [decimal](25, 6) NULL,
	[DisAmt] [decimal](25, 6) NULL,
	[Cby] [int] NULL,
	[CDate] [datetime] NULL,
	[Status] [int] NULL,
	[SRInvID] [int] NULL,
	[SerialNo] [int] NULL,
	[ReturnTransType] [int] NULL,
	[MRP] [decimal](25, 6) NULL,
	[Latitude] [nvarchar](255) NULL,
	[Longtitude] [nvarchar](255) NULL,
	[TranStartTime] [datetime] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranWebSalesReturn]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_TranWebSalesReturn] ON [dbo].[tblTranWebSalesReturn]
(
	[SRID] ASC,
	[CustID] ASC,
	[ProdID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblUpdateLoginHistory]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblUpdateLoginHistory](
	[UID] [int] NULL,
	[LogTime] [datetime] NULL,
	[LogInOut] [int] NULL,
	[Latitude] [nvarchar](255) NULL,
	[Longtitude] [nvarchar](255) NULL,
	[ID] [int] IDENTITY(1,1) NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblVehicle]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblVehicle](
	[VehicleID] [int] IDENTITY(1,1) NOT NULL,
	[VehicleNo] [nvarchar](255) NOT NULL,
	[VehicleName] [nvarchar](255) NOT NULL,
	[DOPurchase] [date] NULL,
	[InsuranceDate] [date] NULL,
	[InsuranceExpire] [date] NULL,
	[PrimiumAmt] [decimal](25, 6) NULL,
	[Active] [int] NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblWEBClosingStockUpdate]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblWEBClosingStockUpdate](
	[CustID] [int] NULL,
	[Date] [date] NULL,
	[ProdID] [int] NULL,
	[Qty] [decimal](25, 6) NULL,
	[Cby] [int] NULL,
	[CDate] [datetime] NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblWEBClosingStockUpdateDetail]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblWEBClosingStockUpdateDetail](
	[HID] [int] NULL,
	[ProdID] [int] NULL,
	[Qty] [decimal](25, 6) NULL,
	[DiffQty] [decimal](25, 6) NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblWEBClosingStockUpdateHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblWEBClosingStockUpdateHeader](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[Date] [date] NULL,
	[CustID] [int] NULL,
	[CBy] [tinyint] NULL,
	[CDate] [datetime] NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblWebMastMenus]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblWebMastMenus](
	[MenuId] [int] NULL,
	[MenuName] [nvarchar](255) NOT NULL,
	[MenuParentId] [int] NULL,
	[MenuChildLevel] [int] NULL,
	[MenuTree] [int] NULL,
	[LocationName] [nvarchar](255) NULL,
	[Permission] [nvarchar](255) NULL,
	[Active] [int] NULL,
	[DisplayIndex] [int] NULL,
	[IsMenu] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_WebMastMenus]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_WebMastMenus] ON [dbo].[tblWebMastMenus]
(
	[MenuId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblWEBSyncTables]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblWEBSyncTables](
	[ID] [smallint] IDENTITY(1,1) NOT NULL,
	[CompanyCode] [nvarchar](50) NULL,
	[TableName] [nvarchar](255) NULL,
	[SyncDate] [datetime] NULL,
	[MastTypeID] [smallint] NULL,
	[IsSync] [tinyint] NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblWEBUploadImages]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblWEBUploadImages](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[CustID] [smallint] NULL,
	[ImageSource] [varbinary](max) NULL,
	[Latitude] [nvarchar](max) NULL,
	[Longtitude] [nvarchar](max) NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblWebUserFunctionality]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblWebUserFunctionality](
	[UserId] [int] NOT NULL,
	[PermissionFormId] [int] NULL,
	[MenuPermission] [int] NULL,
	[CBy] [int] NULL,
	[CDate] [datetime] NULL,
	[MBy] [int] NULL,
	[MDate] [datetime] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_WebUserFunctionality]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE CLUSTERED INDEX [IX_WebUserFunctionality] ON [dbo].[tblWebUserFunctionality]
(
	[UserId] ASC,
	[MenuPermission] ASC,
	[PermissionFormId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblWeekCycle]    Script Date: 31/03/2026 07:14:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tblWeekCycle](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[WeekDays] [nvarchar](255) NULL,
	[Active] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Index [IX_ManageUsersID]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE NONCLUSTERED INDEX [IX_ManageUsersID] ON [dbo].[tblManageUsers]
(
	[userid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_MastBankID]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE NONCLUSTERED INDEX [IX_MastBankID] ON [dbo].[tblMastBank]
(
	[BankId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_MastBankAccountID]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE NONCLUSTERED INDEX [IX_MastBankAccountID] ON [dbo].[tblMastBankAccount]
(
	[BankACId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_MastBankBranchID]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE NONCLUSTERED INDEX [IX_MastBankBranchID] ON [dbo].[tblMastBankBranch]
(
	[Branchidentid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_MastChequeBookID]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE NONCLUSTERED INDEX [IX_MastChequeBookID] ON [dbo].[tblMastChequeBook]
(
	[ChequebookId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_tblUSER]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE NONCLUSTERED INDEX [IX_tblUSER] ON [dbo].[tblMasterHistoryData]
(
	[Mby] ASC,
	[Cby] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_MastLocation]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE NONCLUSTERED INDEX [IX_MastLocation] ON [dbo].[tblMastLocation]
(
	[LocationId] ASC,
	[LocationName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_MastProductID]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE NONCLUSTERED INDEX [IX_MastProductID] ON [dbo].[tblMastProduct]
(
	[BrandID] ASC,
	[CategoryID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_MastSalesMan]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE NONCLUSTERED INDEX [IX_MastSalesMan] ON [dbo].[tblMastSalesMan]
(
	[SalesmanId] ASC,
	[SalesmanName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_MastTax]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE NONCLUSTERED INDEX [IX_MastTax] ON [dbo].[tblMastTax]
(
	[TaxID] ASC,
	[TaxName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_MastTaxComponent]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE NONCLUSTERED INDEX [IX_MastTaxComponent] ON [dbo].[tblMastTaxComponent]
(
	[TaxId] ASC,
	[TaxName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_OrgHierarchyLevelDefn]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE NONCLUSTERED INDEX [IX_OrgHierarchyLevelDefn] ON [dbo].[tblOrgHierarchyLevelDefn]
(
	[OrganizationLevel] ASC,
	[OrganizationParentID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_PaymentMode]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE NONCLUSTERED INDEX [IX_PaymentMode] ON [dbo].[tblPaymentMode]
(
	[Id] ASC,
	[PaymentMode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranBillDetailTx]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE NONCLUSTERED INDEX [IX_TranBillDetailTx] ON [dbo].[tblTranBillDetail]
(
	[TaxID] ASC,
	[UomID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranCollectionHeaderBS]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE NONCLUSTERED INDEX [IX_TranCollectionHeaderBS] ON [dbo].[tblTranCollectionHeader]
(
	[BeatID] ASC,
	[SalesManID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranContraSToAcc]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE NONCLUSTERED INDEX [IX_TranContraSToAcc] ON [dbo].[tblTranContra]
(
	[SalesManId] ASC,
	[TAAccountID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranDispatchDetailID]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE NONCLUSTERED INDEX [IX_TranDispatchDetailID] ON [dbo].[tblTranDispatchDetail]
(
	[InventoryId] ASC,
	[TaxId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranDispatchHeaderID]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE NONCLUSTERED INDEX [IX_TranDispatchHeaderID] ON [dbo].[tblTranDispatchHeader]
(
	[InvoiceId] ASC,
	[BeatID] ASC,
	[SalesManID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranGRNDetailID]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE NONCLUSTERED INDEX [IX_TranGRNDetailID] ON [dbo].[tblTranGRNDetail]
(
	[TaxID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_TranOrderCollectionID]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE NONCLUSTERED INDEX [IX_TranOrderCollectionID] ON [dbo].[tblTranOrderCollection]
(
	[BeatID] ASC,
	[SalesManID] ASC,
	[InvoiceNo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_TranOrderPaymentID]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE NONCLUSTERED INDEX [IX_TranOrderPaymentID] ON [dbo].[tblTranOrderPayment]
(
	[BillNo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranOrderTakenID]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE NONCLUSTERED INDEX [IX_TranOrderTakenID] ON [dbo].[tblTranOrderTaken]
(
	[BeatID] ASC,
	[SalesManID] ASC,
	[InvoiceID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranPRVoucherID]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE NONCLUSTERED INDEX [IX_TranPRVoucherID] ON [dbo].[tblTranPRVoucher]
(
	[FAAccountID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranPurchaseOrderID]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE NONCLUSTERED INDEX [IX_TranPurchaseOrderID] ON [dbo].[tblTranPurchaseOrder]
(
	[GRNID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_tblTranRepackingHeader]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE NONCLUSTERED INDEX [IX_tblTranRepackingHeader] ON [dbo].[tblTranRepackingHeader]
(
	[InventoryID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranSalesDetailID]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE NONCLUSTERED INDEX [IX_TranSalesDetailID] ON [dbo].[tblTranSalesDetail]
(
	[InventoryId] ASC,
	[TaxId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_TranSalesHeaderID]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE NONCLUSTERED INDEX [IX_TranSalesHeaderID] ON [dbo].[tblTranSalesHeader]
(
	[BeetId] ASC,
	[SalesManId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_TransGSTInfoID]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE NONCLUSTERED INDEX [IX_TransGSTInfoID] ON [dbo].[tblTransGSTInfo]
(
	[TaxID] ASC,
	[TaxTypeID] ASC,
	[TaxCompID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [IX_tblTranWebSalesReturn]    Script Date: 31/03/2026 07:14:11 PM ******/
CREATE NONCLUSTERED INDEX [IX_tblTranWebSalesReturn] ON [dbo].[tblTranWebSalesReturn]
(
	[BeatID] ASC,
	[SalesManID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
ALTER TABLE [dbo].[tblAccountType] ADD  CONSTRAINT [DF_tblAccountType_Active]  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblCollPMDetails] ADD  CONSTRAINT [DF_tblCollPMDetails_Date]  DEFAULT (NULL) FOR [Date]
GO
ALTER TABLE [dbo].[tblCollPMDetails] ADD  CONSTRAINT [DF_tblCollPMDetails_Status]  DEFAULT ((1)) FOR [Status]
GO
ALTER TABLE [dbo].[tblConvertionType] ADD  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblCustBeatAndSalesman] ADD  DEFAULT (getdate()) FOR [CDate]
GO
ALTER TABLE [dbo].[tblDGVColumnWidthHeaderFormat] ADD  DEFAULT ((0)) FOR [GridHidden]
GO
ALTER TABLE [dbo].[tblFAAccount] ADD  CONSTRAINT [DF_TblFAAccount_Active]  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblFAGroup] ADD  CONSTRAINT [DF_tblFAGroup_ParentGroup]  DEFAULT ((0)) FOR [ParentGroup]
GO
ALTER TABLE [dbo].[tblFAGroup] ADD  CONSTRAINT [DF_tblFAGroup_AccountType]  DEFAULT ((0)) FOR [AccountType]
GO
ALTER TABLE [dbo].[tblFAGroup] ADD  CONSTRAINT [DF_tblFaAccountGroup_Active]  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblFAJournal] ADD  CONSTRAINT [DF_tblFANoteDetails_Credit]  DEFAULT ((0.00)) FOR [Credit]
GO
ALTER TABLE [dbo].[tblFAJournal] ADD  CONSTRAINT [DF_tblFANoteDetails_Debit]  DEFAULT ((0.00)) FOR [Debit]
GO
ALTER TABLE [dbo].[tblFAJournal] ADD  CONSTRAINT [DF_tblFANoteDetails_Status]  DEFAULT ((1)) FOR [Status]
GO
ALTER TABLE [dbo].[tblFAJournal] ADD  CONSTRAINT [DF_tblFAJournal_Adjusment]  DEFAULT ((0)) FOR [Adjusment]
GO
ALTER TABLE [dbo].[tblFAType] ADD  CONSTRAINT [DF_tblFAType_Active]  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblInventoryHeader] ADD  CONSTRAINT [DF_tblInventoryHeader_Status]  DEFAULT ((1)) FOR [Status]
GO
ALTER TABLE [dbo].[tblInventoryHeader] ADD  DEFAULT ((0)) FOR [ConvertionTypeId]
GO
ALTER TABLE [dbo].[tblManageRole] ADD  CONSTRAINT [DF_tblManageRole_Active]  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblManageUsers] ADD  CONSTRAINT [DF_tblManageUsers_Active]  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblMastBank] ADD  CONSTRAINT [DF_tblMastBank_Active]  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblMastBankAccount] ADD  CONSTRAINT [DF_tblMastBankAccount_Active]  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblMastBankBranch] ADD  CONSTRAINT [DF_tblMastBankBranch_Active]  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblMastBeat] ADD  CONSTRAINT [DF_tblmastBeat_active]  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblMastChequeBook] ADD  CONSTRAINT [DF_tblMastChequeBook_Active]  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblMastChequeBookDetail] ADD  CONSTRAINT [DF_tblMastChequeBookDetail_Status]  DEFAULT ((1)) FOR [Status]
GO
ALTER TABLE [dbo].[tblMastCreditTerm] ADD  CONSTRAINT [DF_tblMastCreditTerm_Active]  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblMastCustomer] ADD  CONSTRAINT [DF_tblMastCustomer_AUD]  DEFAULT ((0)) FOR [AUD]
GO
ALTER TABLE [dbo].[tblMastCustomer] ADD  CONSTRAINT [DF_tblMastCustomer_CreditTermId]  DEFAULT ((0)) FOR [CreditTermId]
GO
ALTER TABLE [dbo].[tblMastCustomer] ADD  CONSTRAINT [DF_tblMastCustomer_PaymentModeId]  DEFAULT ((0)) FOR [PaymentModeId]
GO
ALTER TABLE [dbo].[tblMastCustomer] ADD  CONSTRAINT [DF_tblMastCustomer_AreaId]  DEFAULT ((0)) FOR [AreaId]
GO
ALTER TABLE [dbo].[tblMastCustomer] ADD  CONSTRAINT [DF_tblMastCustomer_Sysava]  DEFAULT ((0)) FOR [Sysava]
GO
ALTER TABLE [dbo].[tblMastCustomer] ADD  CONSTRAINT [DF_tblMastCustomer_Active]  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblMastCustomer] ADD  DEFAULT ((0)) FOR [TCSTax]
GO
ALTER TABLE [dbo].[tblMastCustomerType] ADD  CONSTRAINT [DF_tblCustomerType_Active]  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblMastLocation] ADD  CONSTRAINT [DF_tblMastLocation_Active]  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblMastManufacturer] ADD  CONSTRAINT [DF_tblMastManufacturer_Active]  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblMastProduct] ADD  CONSTRAINT [DF_tblMastProduct_TrackBatch]  DEFAULT ((0)) FOR [TrackBatch]
GO
ALTER TABLE [dbo].[tblMastProduct] ADD  CONSTRAINT [DF_tblMastProduct_TrackPDK]  DEFAULT ((0)) FOR [TrackPDK]
GO
ALTER TABLE [dbo].[tblMastProduct] ADD  CONSTRAINT [DF_tblMastProduct_TrackInventory]  DEFAULT ((0)) FOR [TrackInventory]
GO
ALTER TABLE [dbo].[tblMastProduct] ADD  CONSTRAINT [DF_tblMastProduct_TrackSerial]  DEFAULT ((0)) FOR [TrackSerial]
GO
ALTER TABLE [dbo].[tblMastProduct] ADD  CONSTRAINT [DF_tblMastProduct_TrackAttribute]  DEFAULT ((0)) FOR [DateFormat]
GO
ALTER TABLE [dbo].[tblMastProduct] ADD  CONSTRAINT [DF_tblMastProduct_Barcode]  DEFAULT ((0)) FOR [Barcode]
GO
ALTER TABLE [dbo].[tblMastProduct] ADD  CONSTRAINT [DF__tblMastPr__Barco__5E8A0973]  DEFAULT ((0)) FOR [BarcodeUomId]
GO
ALTER TABLE [dbo].[tblMastProduct] ADD  CONSTRAINT [DF__tblMastPr__Barco__5F7E2DAC]  DEFAULT ((0)) FOR [BarcodePriceId]
GO
ALTER TABLE [dbo].[tblMastProduct] ADD  CONSTRAINT [DF_tblMastProduct_ReportingQty]  DEFAULT ((1)) FOR [ReportingQty]
GO
ALTER TABLE [dbo].[tblMastProduct] ADD  DEFAULT ((0)) FOR [ChargesPern]
GO
ALTER TABLE [dbo].[tblMastProductGroup] ADD  CONSTRAINT [DF_tblMastProductGroup_Active]  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblMastReason] ADD  CONSTRAINT [DF_tblmastReason_Active]  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblMastSalesMan] ADD  CONSTRAINT [DF_tblMastSalesMan_Experience]  DEFAULT ((0)) FOR [ExperienceMonth]
GO
ALTER TABLE [dbo].[tblMastSalesMan] ADD  CONSTRAINT [DF_tblMastSalesMan_Active]  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblMastSalesManGroup] ADD  CONSTRAINT [DF_tblMastSalesManGroup_Active]  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblMastTax] ADD  CONSTRAINT [DF_tblMastTax_Active]  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblMastTax] ADD  DEFAULT ((0.00)) FOR [GUOM]
GO
ALTER TABLE [dbo].[tblMastTax] ADD  DEFAULT ((0.00)) FOR [IUOM]
GO
ALTER TABLE [dbo].[tblMastTaxComponent] ADD  CONSTRAINT [DF_tblMastTaxComponent_Active]  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblMastTaxType] ADD  CONSTRAINT [DF_tblMastTaxType_Active]  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblMastUom] ADD  CONSTRAINT [DF_tblMastUom_Active]  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblNoteDetails] ADD  CONSTRAINT [DF_tblNoteDetails_Status]  DEFAULT ((1)) FOR [Status]
GO
ALTER TABLE [dbo].[tblPaymentMode] ADD  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblPaymentPMDetail] ADD  CONSTRAINT [DF_tblPaymentPMDetail_Status]  DEFAULT ((1)) FOR [Status]
GO
ALTER TABLE [dbo].[tblPrintConfig] ADD  CONSTRAINT [DF_tblPrintConfig_Active]  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblPrintConfig] ADD  DEFAULT ((0)) FOR [WebPrint]
GO
ALTER TABLE [dbo].[tblPrintConfigDetail] ADD  CONSTRAINT [DF_tblPrintConfigDetail_Footer]  DEFAULT ((0)) FOR [Footer]
GO
ALTER TABLE [dbo].[tblPrintConfigDetail] ADD  DEFAULT ((0)) FOR [WrapText]
GO
ALTER TABLE [dbo].[tblPrinterConfig] ADD  DEFAULT ((0)) FOR [NoCopies]
GO
ALTER TABLE [dbo].[tblPrinterConfig] ADD  DEFAULT ((0)) FOR [EmailYesNo]
GO
ALTER TABLE [dbo].[tblPrintPaperSize] ADD  CONSTRAINT [DF_tblPrintPaperSize_Active]  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblProdInventory] ADD  CONSTRAINT [DF_tblProdInventory_RecdQty]  DEFAULT ((0)) FOR [RecdQty]
GO
ALTER TABLE [dbo].[tblProdInventory] ADD  CONSTRAINT [DF_tblProdInventory_RecdFreeQty]  DEFAULT ((0)) FOR [RecdFreeQty]
GO
ALTER TABLE [dbo].[tblProdInventory] ADD  CONSTRAINT [DF_tblProdInventory_RecdDmgQty]  DEFAULT ((0)) FOR [RecdDmgQty]
GO
ALTER TABLE [dbo].[tblProdInventory] ADD  CONSTRAINT [DF_tblProdInventory_ActualQty]  DEFAULT ((0)) FOR [ActualQty]
GO
ALTER TABLE [dbo].[tblProdInventory] ADD  CONSTRAINT [DF_tblProdInventory_ActualFreeQty]  DEFAULT ((0)) FOR [ActualFreeQty]
GO
ALTER TABLE [dbo].[tblProdInventory] ADD  CONSTRAINT [DF_tblProdInventory_ActualDmgQty]  DEFAULT ((0)) FOR [ActualDmgQty]
GO
ALTER TABLE [dbo].[tblProdInventory] ADD  CONSTRAINT [DF_tblProdInventory_PRQty]  DEFAULT ((0)) FOR [PRQty]
GO
ALTER TABLE [dbo].[tblProdInventory] ADD  CONSTRAINT [DF_tblProdInventory_PRFreeQty]  DEFAULT ((0)) FOR [PRFreeQty]
GO
ALTER TABLE [dbo].[tblProdInventory] ADD  CONSTRAINT [DF_tblProdInventory_PRDmgQty]  DEFAULT ((0)) FOR [PRDmgQty]
GO
ALTER TABLE [dbo].[tblProdInventory] ADD  CONSTRAINT [DF_tblProdInventory_SRQty]  DEFAULT ((0)) FOR [SRQty]
GO
ALTER TABLE [dbo].[tblProdInventory] ADD  CONSTRAINT [DF_tblProdInventory_SRFreeQty]  DEFAULT ((0)) FOR [SRFreeQty]
GO
ALTER TABLE [dbo].[tblProdInventory] ADD  CONSTRAINT [DF_tblProdInventory_SRDmgQty]  DEFAULT ((0)) FOR [SRDmgQty]
GO
ALTER TABLE [dbo].[tblProdInventory] ADD  CONSTRAINT [DF_tblProdInventory_PkgDate]  DEFAULT (NULL) FOR [PkgDate]
GO
ALTER TABLE [dbo].[tblProdInventory] ADD  CONSTRAINT [DF_tblProdInventory_ExpiryDate]  DEFAULT (NULL) FOR [ExpiryDate]
GO
ALTER TABLE [dbo].[tblProdInventory] ADD  CONSTRAINT [DF_tblProdInventory_MRPONPrice]  DEFAULT ((0)) FOR [MRPONPrice]
GO
ALTER TABLE [dbo].[tblQutationDetail] ADD  DEFAULT ((0.00)) FOR [DetailMRP]
GO
ALTER TABLE [dbo].[tblReportPrintConfigDetail] ADD  CONSTRAINT [DF_tblReportPrintConfigDetail_Bold]  DEFAULT ((0)) FOR [Bold]
GO
ALTER TABLE [dbo].[tblReportPrintConfigDetail] ADD  CONSTRAINT [DF_tblReportPrintConfigDetail_Italic]  DEFAULT ((0)) FOR [Italic]
GO
ALTER TABLE [dbo].[tblReportPrintConfigDetail] ADD  CONSTRAINT [DF_tblReportPrintConfigDetail_Underline]  DEFAULT ((0)) FOR [Underline]
GO
ALTER TABLE [dbo].[tblReportPrintConfigDetail] ADD  CONSTRAINT [DF_tblReportPrintConfigDetail_Everypage]  DEFAULT ((0)) FOR [Everypage]
GO
ALTER TABLE [dbo].[tblReportViewer] ADD  CONSTRAINT [DF_tblReportViewer_Active]  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblReprintBarcodeDetail] ADD  DEFAULT ((0)) FOR [Price]
GO
ALTER TABLE [dbo].[tblsecretQuestion] ADD  CONSTRAINT [DF_tblsecretQuestion_Active]  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblSMSSendTranactions] ADD  DEFAULT ((0)) FOR [CreateYesNo]
GO
ALTER TABLE [dbo].[tblTran_Sale_Bill_PaymentDetail] ADD  CONSTRAINT [DF_tblTranSalePaymentDetail_TransId]  DEFAULT ((0)) FOR [TransId]
GO
ALTER TABLE [dbo].[tblTranBillDetail] ADD  CONSTRAINT [DF__tblTranBi__Reaso__68536ACF]  DEFAULT ((0)) FOR [ReasonId]
GO
ALTER TABLE [dbo].[tblTranBillHeader] ADD  CONSTRAINT [DF_tblTranBillHeader_OrgId]  DEFAULT ((0)) FOR [OrgId]
GO
ALTER TABLE [dbo].[tblTranChequeDeposit] ADD  CONSTRAINT [DF__tblTranCh__Depos__2C2A3D86]  DEFAULT ((0)) FOR [DepositRefId]
GO
ALTER TABLE [dbo].[tblTranChequeDeposit] ADD  CONSTRAINT [DF__tblTranCh__Chaqu__2B36194D]  DEFAULT ((0)) FOR [ChaqueVoucherId]
GO
ALTER TABLE [dbo].[tblTranChequeDeposit] ADD  CONSTRAINT [DF__tblTranCh__Charg__2A41F514]  DEFAULT ((0)) FOR [ChargesVoucherId]
GO
ALTER TABLE [dbo].[tblTranCollectionHeader] ADD  CONSTRAINT [DF_tblTranCollectionHeader_Balance]  DEFAULT ((0)) FOR [Balance]
GO
ALTER TABLE [dbo].[tblTranCollectionHeader] ADD  CONSTRAINT [DF_tblTransCollectionHeader_Status]  DEFAULT ((0)) FOR [Status]
GO
ALTER TABLE [dbo].[tblTranCollectionHeader] ADD  CONSTRAINT [DF_tblTranCollectionHeader_BRSStatus]  DEFAULT ((0)) FOR [BRSStatus]
GO
ALTER TABLE [dbo].[tblTranCollectionHeader] ADD  DEFAULT ((0)) FOR [BTMode]
GO
ALTER TABLE [dbo].[tblTranDispatchDetail] ADD  DEFAULT ('0.00') FOR [DetailMRP]
GO
ALTER TABLE [dbo].[tblTranDispatchHeader] ADD  CONSTRAINT [DF_tblTranDispatchHeader_InvoiceId]  DEFAULT ((0)) FOR [InvoiceId]
GO
ALTER TABLE [dbo].[tblTranGRNHeader] ADD  CONSTRAINT [DF_tblTranGRNHeader_PaymentMode]  DEFAULT ((0)) FOR [PaymentModeId]
GO
ALTER TABLE [dbo].[tblTranGRNHeader] ADD  CONSTRAINT [DF_tblTransGRNHeader_Status]  DEFAULT ((1)) FOR [Status]
GO
ALTER TABLE [dbo].[tblTranGRNHeader] ADD  CONSTRAINT [DF_tblTranGRNHeader_OrgId]  DEFAULT ((0)) FOR [OrgId]
GO
ALTER TABLE [dbo].[tblTranGRNHeader] ADD  CONSTRAINT [DF_tblTranGRNHeader_IsGrnFromPo]  DEFAULT ((0)) FOR [IsGrnFromPo]
GO
ALTER TABLE [dbo].[tblTranOrderCollection] ADD  DEFAULT ((1)) FOR [Status]
GO
ALTER TABLE [dbo].[tblTranPaymentHeader] ADD  CONSTRAINT [DF_tblTranPaymentHeader_Status]  DEFAULT ((1)) FOR [Status]
GO
ALTER TABLE [dbo].[tblTranPaymentHeader] ADD  DEFAULT ((0)) FOR [BTMode]
GO
ALTER TABLE [dbo].[tblTranSalesDetail] ADD  CONSTRAINT [DF_tblTranSalesDetail_TaxId]  DEFAULT ((0)) FOR [TaxId]
GO
ALTER TABLE [dbo].[tblTranSalesDetail] ADD  CONSTRAINT [DF__tblTranSa__Reaso__5ECA0095]  DEFAULT ((0)) FOR [ReasonId]
GO
ALTER TABLE [dbo].[tblTranSalesDetail] ADD  DEFAULT ((0.00)) FOR [DetailMRP]
GO
ALTER TABLE [dbo].[tblTranSalesHeader] ADD  CONSTRAINT [DF_tblTranSalesHeader_TotalTradeDisc]  DEFAULT ((0)) FOR [TotalTradeDiscAmt]
GO
ALTER TABLE [dbo].[tblTranSalesHeader] ADD  CONSTRAINT [DF_tblTranSalesHeader_TotalOtherDisc]  DEFAULT ((0)) FOR [AdditionalDiscAmt]
GO
ALTER TABLE [dbo].[tblTranSalesHeader] ADD  CONSTRAINT [DF_tblTranSalesHeader_AdjNegative]  DEFAULT ((0)) FOR [CreditNoteAdjAmt]
GO
ALTER TABLE [dbo].[tblTranSalesHeader] ADD  CONSTRAINT [DF_tblTranSalesHeader_TotalUserDisc]  DEFAULT ((0)) FOR [TotalUserDiscAmt]
GO
ALTER TABLE [dbo].[tblTranSalesHeader] ADD  CONSTRAINT [DF_tblTranSalesHeader_TotalProdDisc]  DEFAULT ((0)) FOR [TotalProdDiscAmt]
GO
ALTER TABLE [dbo].[tblTranSalesHeader] ADD  CONSTRAINT [DF_tblTranSalesHeader_GrossAmt]  DEFAULT ((0)) FOR [GrossAmt]
GO
ALTER TABLE [dbo].[tblTranSalesHeader] ADD  CONSTRAINT [DF_tblTranSalesHeader_TotalTaxAmt]  DEFAULT ((0)) FOR [TotalTaxAmt]
GO
ALTER TABLE [dbo].[tblTranSalesHeader] ADD  CONSTRAINT [DF_tblTranSalesHeader_TotalDiscountAmt]  DEFAULT ((0)) FOR [TotalDiscountAmt]
GO
ALTER TABLE [dbo].[tblTranSalesHeader] ADD  CONSTRAINT [DF_tblTranSalesHeader_NetAmt]  DEFAULT ((0)) FOR [NetAmt]
GO
ALTER TABLE [dbo].[tblTranSalesHeader] ADD  CONSTRAINT [DF_tblTranSalesHeader_Balance]  DEFAULT ((0)) FOR [Balance]
GO
ALTER TABLE [dbo].[tblTranSalesHeader] ADD  CONSTRAINT [DF_tblTransSalesHeader_Status]  DEFAULT ((1)) FOR [Status]
GO
ALTER TABLE [dbo].[tblTranSalesHeader] ADD  CONSTRAINT [DF_tblTranSalesHeader_OrgId]  DEFAULT ((0)) FOR [OrgId]
GO
ALTER TABLE [dbo].[tblTranSalesHeader] ADD  CONSTRAINT [DF__tblTranSa__Trans__7D8391DF]  DEFAULT ((1)) FOR [TransactionType]
GO
ALTER TABLE [dbo].[tblTransName] ADD  CONSTRAINT [DF_tblTransName_Active]  DEFAULT ((1)) FOR [Active]
GO
ALTER TABLE [dbo].[tblFinancialParameterInfo]  WITH CHECK ADD  CONSTRAINT [FK_tblFinancialParameterInfo_tblFinancialParameterInfo] FOREIGN KEY([ParamID])
REFERENCES [dbo].[tblFinancialParameterInfo] ([ParamID])
GO
ALTER TABLE [dbo].[tblFinancialParameterInfo] CHECK CONSTRAINT [FK_tblFinancialParameterInfo_tblFinancialParameterInfo]
GO
ALTER TABLE [dbo].[tblFinancialParameterInfo]  WITH CHECK ADD  CONSTRAINT [FK_tblFinancialParameterInfo_tblFinancialParamName] FOREIGN KEY([ParamName])
REFERENCES [dbo].[tblFinancialParamName] ([ParamID])
GO
ALTER TABLE [dbo].[tblFinancialParameterInfo] CHECK CONSTRAINT [FK_tblFinancialParameterInfo_tblFinancialParamName]
GO

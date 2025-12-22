using Prosol.Core.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProsolOnline.Models
{
    public class CatAssetModel
    {
        public string _id { get; set; }
        public string Noun { get; set; }
        public string Modifier { get; set; }

        public List<Asset_AttributeList> Characteristics { get; set; }
        //TAR
        public string SiteId { get; set; }
        public string AssetNo { get; set; }
        public string pvAssetNo { get; set; }
        public string AssetQRCode { get; set; }
        public string Description { get; set; }
        public string Description_ { get; set; }
        public string Location { get; set; }
        public string LocationHierarchy { get; set; }
        public string Cluster { get; set; }
        public string Parent { get; set; }
        public string HighLevelLocation { get; set; }
        public string ClassificationHierarchyDesc { get; set; }
        public string AggregatedClassSpecAttr { get; set; }
        public string Status { get; set; }
        public string AssetType { get; set; }
        public string FailureCode { get; set; }
        public string Priority { get; set; }
        public string FixedAssetNo { get; set; }
        public string MaintaineBy { get; set; }
        public string ReportGroup { get; set; }
        public string GL_Account { get; set; }
        public string CapexGL_Account { get; set; }
        public string WarrentyExpDate { get; set; }
        public string Name { get; set; }
        public string SerialNo { get; set; }
        public string ModelNo { get; set; }
        public string ModelYear { get; set; }
        public string LegacyAssetNo { get; set; }
        public string AssCondition { get; set; }
        public string OwnedBySite { get; set; }
        public string Vendor { get; set; }
        public string Manufacturer { get; set; }
        public string PurchaseDate { get; set; }
        public string PurchasePrice { get; set; }
        public string InstallDate { get; set; }
        public string PO_Contract { get; set; }
        public string LoadCertExpDate { get; set; }
        public string CalCertExpDate { get; set; }
        public string CertExpDate { get; set; }
        public string TrafficCertExpDate { get; set; }
        public string ManagedBy { get; set; }

        //

        public string UniqueId { get; set; }
        public string Barcode { get; set; }
        public string NewTagNo { get; set; }
        public string VirtualTagNo { get; set; }
        public string SiteName { get; set; }
        public string SiteType { get; set; }
        public string CompanyCode { get; set; }
        public string SAP_Equipment { get; set; }
        public string OldTagNo { get; set; }
        public string AssetSubNo { get; set; }
        public string ObjectId { get; set; }
        public string ObjectType { get; set; }
        public string FuncLocDesc { get; set; }
        public string Business { get; set; }
        public string MajorClass { get; set; }
        public string MinorClass { get; set; }
        public string EquipmentClass { get; set; }
        public string EquipmentType { get; set; }
        public string Region { get; set; }
        public string City { get; set; }
        public string Area { get; set; }
        public string SubArea { get; set; }
        public string Function { get; set; }
        public string Identifier { get; set; }
        public string OldFunLoc { get; set; }
        public string BOM { get; set; }
        public string FLOC_Code { get; set; }
        public string EquipmentDesc { get; set; }
        public string Equipment { get; set; }
        public string Equipment_Short { get; set; }
        public string Equipment_Long { get; set; }
        public string Quantity { get; set; }
        public string UOM { get; set; }
        public string YearOfInstall { get; set; }
        public string Make { get; set; }
        public string YearOfMfr { get; set; }
        public string AdditionalInfo { get; set; }

        public string Idle_Operational { get; set; }
        public AssetGIS gis { get; set; }
        //public string LattitudeStart { get; set; }
        //public string LongitudeEnd { get; set; }
        //public string LattitudeEnd { get; set; }
        //public string LongitudeStart { get; set; }
        public DateTime VerificateionDate { get; set; }
        public string VerifiedBy { get; set; }
        public Building building { get; set; }
        //public string BuildingId { get; set; }
        //public string BuildingName { get; set; }
        //public string Location { get; set; }
        //public string Length { get; set; }
        //public string Width { get; set; }
        //public string Height { get; set; }
        //public string[] BuildingImage { get; set; }

        public Prosol_UpdatedBy User { get; set; }
        public Prosol_UpdatedBy Catalogue { get; set; }
        public Prosol_UpdatedBy Review { get; set; }
        public Prosol_UpdatedBy Release { get; set; }
        public Prosol_UpdatedBy PVuser { get; set; }
        public string Rework { get; set; }
        public string Rework_Remarks { get; set; }
        public string QC_Remarks { get; set; }
        public int ItemStatus { get; set; }
        // public string Function { get; set; }
        public string Plant { get; set; }
        public string Remarks { get; set; }
        public AssetImages Images { get; set; }
        public string Account { get; set; }
        public string CostCenter { get; set; }
        public string CatAccountCode { get; set; }
        public string category_ { get; set; }
        public string AvailabilityofAsset { get; set; }
        public string PresentLocation { get; set; }
        public string ExistingBarCode { get; set; }
        public string BarcodeNumber { get; set; }
        public string No_of_Contract { get; set; }
        public string Nos_Of_AsestMaximo { get; set; }
        public string MaximoAssetInfo { get; set; }
        public string AdditionalNotes { get; set; }
        //Asset Images
        //public string[] NamePlateImge { get; set; }

        //public string[] AssetImage { get; set; }
        //public string[] NewTagImage { get; set; }
        //public string[] OldTagImage { get; set; }
        //public string[] NamePlateText { get; set; }
        //Asset Condition fields
        public AssetCondition Condition { get; set; }
        //public string Corrosion { get; set; }
        //public string Damage { get; set; }
        //public string Leakage { get; set; }
        //public string Vibration { get; set; }
        //public string Temparature { get; set; }
        //public string Smell { get; set; }
        //public string Noise { get; set; }
        //public string Rank { get; set; }
        //public string AssetCondition { get; set; }
        //public string[] CorrosionImage { get; set; }
        //public string[] DamageImage { get; set; }
        //public string[] LeakageImage { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }

        //Finance
        public string ABC_Indicator { get; set; }



        public string MainWork_Center { get; set; }
        public string MaintanancePlant { get; set; }
        public string Warranty_ExpiryDate { get; set; }
        public string PlannerGroup { get; set; }
        public string PlanningPlant { get; set; }
        public string PlantSection { get; set; }
        public string Status_ { get; set; }
        public string Department { get; set; }
        public string Depreciation_Startdate { get; set; }
        public string Transaction_date { get; set; }
        public string Salvage_ResidualValue { get; set; }
        public string OpeningBalance { get; set; }
        public string Addition { get; set; }
        public string Retirement { get; set; }
        public string Accumulated_Depreciation { get; set; }
        public string Depreciation_Year { get; set; }
        public string NetBook_Value { get; set; }
        public List<CLF_Remarks> CLF_Remarks { get; set; }
        public string Ownedby { get; set; }
        public string Operatedby { get; set; }
        public string Maintainer { get; set; }
        public string EnrichedValue { get; set; }
        public string MissingValue { get; set; }
        public string RepeatedValue { get; set; }
        public string Attachment { get; set; }
        public AssetCondition AssetCondition { get; set; }
        public AssetGIS GIS { get; set; }
        public AssetImages AssetImages { get; set; }
        public string Manufacture { get; set; }
        public bool Exchk { get; set; }
        public string Soureurl { get; set; }
        public string assetConditionRemarks { get; set; }
        public string RegNo { get; set; }
        public BOM_ Bom { get; set; }
        //Additional Fields
        //public string Description_ { get; set; }
        public string SourceId { get; set; }
        public string BinNo { get; set; }
        public string ItemNo { get; set; }
        public string ConditionCode { get; set; }
        public string ItemType { get; set; }
        public string ToolRate { get; set; }
        public string DefaultRep { get; set; }
        public string DefaultRepSideId { get; set; }
        public string Maintain_Exception { get; set; }
        public string ExpiryDate { get; set; }
        public string Calendar { get; set; }
        public string Shift { get; set; }
        public string Failure_Consequence { get; set; }
        public string Failure_Hood { get; set; }
        public string CriticalityRange { get; set; }
        public string Criticality { get; set; }
        //public string RegNo { get; set; }
        public string Equ_Replaced { get; set; }
        public string OwnerShipType { get; set; }
        public string LeasedInfo { get; set; }
        public string ServiceAddress { get; set; }
        public string FormattedAddress { get; set; }
        //public string City { get; set; }
        public string StateProvince { get; set; }
        public string ReceivedBy { get; set; }
        public string ReceiptDate { get; set; }
        public string Phy_Ins_Type { get; set; }
        public string ExpectedDate { get; set; }
        public string Estimated_EOL { get; set; }
        public string ReplaceHost { get; set; }
        public string TotalHost { get; set; }
        public string YTDHost { get; set; }
        public string BudgetHost { get; set; }
        public string DailyTarget { get; set; }
        public string Comments { get; set; }
        public string InsuranceCat { get; set; }
        public string InsuranceNo { get; set; }
        public string InsurancePremRate { get; set; }
        public string InsuranceStartDate { get; set; }
        public string InsuranceEndDate { get; set; }
        public string InsurancePremCostYear { get; set; }
        public string StatusDate { get; set; }
        public string TOT_DownTime { get; set; }
        public string ChangeBy { get; set; }
        public string ChangeDate { get; set; }
        public string SLA_GrossMove { get; set; }
        public string SLA_MTBF { get; set; }
        public string SLA_ManMinMove { get; set; }
        public string SLA_SRVCostMove { get; set; }
        public string SLA_Reliablity { get; set; }
        public string SLA_KeyGrossProd { get; set; }
        public string SLA_PartCost { get; set; }
        public string TotalMainCost { get; set; }
        public string TotalMainCostPerHr { get; set; }
        public string Indicator { get; set; }
        public string NetRunning { get; set; }
        public string CreationDate { get; set; }
        public string Memo { get; set; }
        public string DLP_ExpDate { get; set; }
        public string CompanyName { get; set; }
        public bool Doc_Availability { get; set; }
        public string PMNum { get; set; }
        public string LocationCode { get; set; }
        public string LocationDesc { get; set; }
        public string MaintainedByVendor { get; set; }
        public string DlpExpDate { get; set; }
        public string AssetAlias { get; set; }
        public string AssetBook { get; set; }
        public string Importance { get; set; }
        public string OwnedByCluster { get; set; }
        public string OwnedBySubsidiary { get; set; }
        public string TagMethod { get; set; }
        public string MovingEquipment { get; set; }
        public string LifeUnit { get; set; }
        public string MinLife { get; set; }
        public string MaxLife { get; set; }
        public string LocationDescPhy { get; set; }
        public string Sub_FAR { get; set; }
        public string GrantAsset { get; set; }
        public string OrgId { get; set; }
        public string LeasedStartDate { get; set; }
        public string LeasedEndDate { get; set; }
        public string LeasedFocalPoint { get; set; }
        public string ReportStatus { get; set; }

    }
    public class AssetGIS
    {
        public string LattitudeStart { get; set; }
        public string LattitudeEnd { get; set; }
        public string LongitudeStart { get; set; }
        public string LongitudeEnd { get; set; }
        public string Lat_LongLength { get; set; }

    }
    public class AssetImages
    {
        public string[] AssetImage { get; set; }
        public string[] MatImgs { get; set; }
        public string[] NamePlateImge { get; set; }
        public string[] NamePlateImgeTwo { get; set; }
        public string[] NamePlateText { get; set; }
        public string[] NamePlateTextTwo { get; set; }
        public string[] NameplateImgs { get; set; }
        public string[] NewTagImage { get; set; }
        public string[] OldTagImage { get; set; }
        public string[] VirtualTagImage { get; set; }
    }
    public class Building
    {
        public string BuildingId { get; set; }
        public string BuildingName { get; set; }
        public string Location { get; set; }
        public string Length { get; set; }
        public string Width { get; set; }
        public string Height { get; set; }
        public string[] BuildingImage { get; set; }
    }
    public class AssetCondition
    {
        public string Corrosion { get; set; }
        public string Damage { get; set; }
        public string Leakage { get; set; }
        public string Vibration { get; set; }
        public string Temparature { get; set; }
        public string Smell { get; set; }
        public string Noise { get; set; }
        public string Rank { get; set; }
        public string Asset_Condition { get; set; }

        public string[] CorrosionImage { get; set; }
        public string[] DamageImage { get; set; }
        public string[] LeakageImage { get; set; }
    }
    public class CLF_Remarks
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string Remark { get; set; }
        public DateTime? CreatedOn { get; set; }

    }
    public class BOM_
    {

        public string BOMId { get; set; }
        public string BOMDescription { get; set; }
        public string Quantity { get; set; }
        public string UOM { get; set; }
        public List<ASSEMBLY_> Assembly { get; set; }
        public List<MAT_> Mat { get; set; }

    }
    public class ASSEMBLY_
    {

        public string AssemblyId { get; set; }
        public string AssemblyDescription { get; set; }
        public string Quantity { get; set; }
        public string UOM { get; set; }

    }
    public class MAT_
    {

        public string Materialcode { get; set; }
        public string MaterialDescription { get; set; }
        public string Quantity { get; set; }
        public string UOM { get; set; }
        public string Status { get; set; }

    }
}
using ACADEXPORTLib;
using CleanGarbage;
using Kompas6API5;
using Kompas6Constants;
using KompasAPI7;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Kompas6Constants3D;

namespace KompasDxfCreator
{
    public class KompasService
    {
        public KompasObject kompas;
        public static IApplication KompasAPIObject;
        public static KompasObject KompasObject;
        public static int SpecStyleID;
        public static bool isGroup = false;
        public IEmbodimentsManager embodimentsManager;
        public static IApplication NewKompasAPI;
        public KompasService()
        {
            KompasObject kompas = (KompasObject)Marshal.GetActiveObject("KOMPAS.Application.5");

            KompasAPIObject = (IApplication)kompas.ksGetApplication7();

            var doc3D = KompasAPIObject.ActiveDocument;

            IKompasDocument3D1 kompasDocument1 = doc3D as IKompasDocument3D1;

            embodimentsManager = doc3D as IEmbodimentsManager;
        }

        public int GetEmbodimentCount()
        {

            int EmbodimentCount = embodimentsManager.EmbodimentCount;

            return EmbodimentCount;
        }
        public List<string> GetEnbodimentNames()
        {
            List<string> result = new List<string>();
            int EmbodimentCount = embodimentsManager.EmbodimentCount;
            for (int i = 0; i < EmbodimentCount; i++)
            {
                string EName = embodimentsManager.GetEmbodimentMarking(i, ksVariantMarkingTypeEnum.ksVMFullMarking, false);
                result.Add(EName);
            }
            return result;
        }

        public void setEmbodiment(int index)
        {
            embodimentsManager.SetCurrentEmbodiment(index);
        }
        public void setEmbodiment(string name)
        {
            embodimentsManager.SetCurrentEmbodiment(name);

        }

        public void setEmbodimentTest(string name)
        {
            embodimentsManager.SetCurrentEmbodiment(name);

            IKompasDocument3D doc3D = (IKompasDocument3D)KompasAPIObject.ActiveDocument;
            IPart7 part3D = doc3D.TopPart;

            ISheetMetalBendUnfoldParameters sheetMetalBendUnfoldParameters = part3D as ISheetMetalBendUnfoldParameters;

            ISheetMetalContainer sheetMetalContainer = part3D as ISheetMetalContainer;


            bool checkParam = sheetMetalBendUnfoldParameters.IsCreated;

            

           ISurfaceContainer surfaceContainer = part3D as ISurfaceContainer;



            bool check = sheetMetalBendUnfoldParameters.UpdateParam();

            sheetMetalBendUnfoldParameters.Unfold = true;


        }

        public IKompasDocument ExportDxf(string mode, string exportMode, int rotateAngle)
        {
            kompas = (KompasObject)Marshal.GetActiveObject("KOMPAS.Application.5");

            IKompasDocument3D doc3D = (IKompasDocument3D)KompasAPIObject.ActiveDocument;
            IPart7 part3D = doc3D.TopPart;
            int numVerDXF = 0;
            bool createdxf = true;
            bool BendLinesVisible = false;
            string SObozn = "";

            IKompasDocument doc2D;
            ksDocument3D Doc3D1 = (ksDocument3D)kompas.TransferInterface(doc3D, (int)Kompas6Constants.ksAPITypeEnum.ksAPI5Auto, 0);

            NewKompasAPI = KompasAPIObject;

            int count = 100;
            int i = 0;

            Parts7 parts = (doc3D as IKompasDocument3D)?.TopPart.Parts; // получаем список компонентов сборки

            List<string> Obozn = new List<string>();
            Dictionary<string, string> Name = new Dictionary<string, string>();
            Dictionary<string, double> Massa = new Dictionary<string, double>();

            Dictionary<string, string> MateriaL = new Dictionary<string, string>();
            Dictionary<string, string> MaxGabarit = new Dictionary<string, string>();
            IPropertyKeeper propertyKeeper0 = (IPropertyKeeper)part3D;
            IPropertyMng propertyManager = NewKompasAPI as IPropertyMng;
            _Property marking0 = propertyManager.GetProperty(doc3D, 4.0);
            object valueobozn0;
            bool fromSource0;
            propertyKeeper0.GetPropertyValue(marking0, out valueobozn0, true, out fromSource0);

            int coutii = 0, countprogressmax = parts.Count;

            double maxgabarit = 0.0;
            IKompasDocument3D detal3D = (IKompasDocument3D)doc3D;
            IFeature7 f7 = detal3D.TopPart as IFeature7;
            double x1 = 0, y1 = 0, z1 = 0, x2 = 0, y2 = 0, z2 = 0;
            double XGabaritSize = 0, YGabaritSize = 0, ZGabaritSize = 0;

            if (f7.ResultBodies is IBody7)
            {
                IBody7 bb = f7.ResultBodies as IBody7;
                bb.GetGabarit(out x1, out y1, out z1, out x2, out y2, out z2);

                XGabaritSize = Math.Round(x2 - x1, 1, MidpointRounding.ToEven); //'габаритный размер по оси X
                YGabaritSize = Math.Round(y2 - y1, 1, MidpointRounding.ToEven); //'габаритный размер по оси Y
                ZGabaritSize = Math.Round(z2 - z1, 1, MidpointRounding.ToEven); //'габаритный размер по оси Z

                XGabaritSize = Math.Round(XGabaritSize, 1, MidpointRounding.ToEven);
                maxgabarit = XGabaritSize;
                if (YGabaritSize > maxgabarit)
                    maxgabarit = YGabaritSize;
                if (ZGabaritSize > maxgabarit)
                    maxgabarit = ZGabaritSize;

            }

            doc2D = NewKompasAPI.Documents.Add(DocumentTypeEnum.ksDocumentDrawing, false);

            IKompasDocument2D1 doc2D1 = (IKompasDocument2D1)doc2D;
            ILayoutSheets LayoutSheets = doc2D.LayoutSheets;
            ILayoutSheet LayoutSheet1 = LayoutSheets.ItemByNumber[1];
            try
            {
                LayoutSheet1.LayoutStyleNumber = 15;
            }
            catch
            {
                kompas.ksMessage("Не удалось установить стиль 15. Будет установлен стиль 1.");
                LayoutSheet1.LayoutStyleNumber = 1;
            }

            ISheetFormat SheetFormat1 = LayoutSheet1.Format;
            SheetFormat1.VerticalOrientation = false;
            SheetFormat1.Format = ksDocumentFormatEnum.ksFormatA4;
            SheetFormat1.VerticalOrientation = true;

            LayoutSheet1.Update();

            ksDocument2D ksdoc2DApi5old = (ksDocument2D)kompas.TransferInterface(doc2D, (int)Kompas6Constants.ksAPITypeEnum.ksAPI5Auto, 0);

            IKompasDocument2D doc2DApi7old = (IKompasDocument2D)doc2D;
            IViewsAndLayersManager pViewsAndLayersManager = doc2DApi7old.ViewsAndLayersManager;
            IViews pViews = pViewsAndLayersManager.Views;
            IKompasDocument doc3D11 = NewKompasAPI.Documents.Open(doc3D.PathName);
            IKompasDocument3D doc3D2 = (IKompasDocument3D)doc3D11;
            IEmbodimentsManager IMr3D = (IEmbodimentsManager)doc3D2;

            IView lView = pViews.Add(LtViewType.vt_Arbitrary);
            NewKompasAPI.HideMessage = ksHideMessageEnum.ksHideMessageNo;
            if (lView != null)
            {
                IAssociationView assView = null;
                assView = (IAssociationView)lView;

                if (assView != null)
                {
                    assView.SourceFileName = doc3D.PathName; // полный путь с наименованием модели детали
                    assView.ProjectionLink = true;
                    assView.Angle = 0;
                    assView.X = 100;
                    assView.Y = 200;
                    assView.BendLinesVisible = false;
                    assView.BreakLinesVisible = false;
                    assView.HiddenLinesVisible = false;
                    assView.VisibleLinesStyle = (int)ksCurveStyleEnum.ksCSNormal;
                    assView.Unfold = true;
                    if (BendLinesVisible == true)
                        assView.BendLinesVisible = true;

                    assView.Name = (string)valueobozn0; // наименование модели детали
                                                        
                    assView.ProjectionName = mode;                    
                    assView.Update();
                    doc3D.Save();
                    IViewDesignation ivd = (IViewDesignation)lView;
                    if (ivd != null)
                    {
                        ivd.ShowScale = false;
                    }

                }
                IEmbodimentsManager IMr = (IEmbodimentsManager)assView;

                SObozn = embodimentsManager.GetCurrentEmbodimentMarking(ksVariantMarkingTypeEnum.ksVMFullMarking, false);

                if (IMr3D.EmbodimentCount > 0)
                {
                    IMr.SetCurrentEmbodiment(SObozn);
                }
                else
                {
                    IMr.SetCurrentEmbodiment(SObozn);
                }

                assView.Update();
                doc2D1.RebuildDocument();
                assView.Unfold = true;
                assView.Update();

            }
            lView.Scale = 1.0;
            lView.Update();

            IKompasDocument2D doc2DApi7new = (IKompasDocument2D)NewKompasAPI.Documents.Add(DocumentTypeEnum.ksDocumentFragment, false);
            ksDocument2D ksdoc2DApi5new = (ksDocument2D)kompas.TransferInterface(doc2DApi7new, (int)Kompas6Constants.ksAPITypeEnum.ksAPI5Auto, 0);                        

            CleanGarbage.CleanGab(doc2DApi7old, ksdoc2DApi5old, ref doc2DApi7new, ref ksdoc2DApi5new, BendLinesVisible);

            string transitPath = $@"{doc3D.Path}{embodimentsManager.GetCurrentEmbodimentMarking(ksVariantMarkingTypeEnum.ksVMFullMarking, false)}.frw";

            ksdoc2DApi5new.ksSelectGroup(0, 1, -20000, -20000, 20000, 20000);
            
            ksdoc2DApi5new.ksRotateObj(0, 0, 0, rotateAngle);

            doc2DApi7new.SaveAs(transitPath);

            if (createdxf == true)
            {
                string HWID, PathVKompas;
                using (var hklm = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
                using (var key = hklm.OpenSubKey(@"Software\\ASCON\\KOMPAS-3D"))
                {
                    HWID = key.GetValue("CurrentExe").ToString();
                }

                PathVKompas = HWID.Substring(0, HWID.IndexOf("Bin"));
                PathVKompas = PathVKompas + "\\Libs\\ImpExp\\dwgdxfExp.rtw";

                IConverter pConverterDXF = NewKompasAPI.get_Converter(PathVKompas);

                Object convParam = pConverterDXF.ConverterParameters(1);

                IAutoCadExportParam DWG1 = (IAutoCadExportParam)convParam;
                DWG1.ColorByLayer = true;

                switch (exportMode)
                {
                    case "v2000":
                        DWG1.AcadFileVersion = ksAutoCadFileVersionEnum.ksAutocad_v15;
                        break;
                    case "v2004":
                        DWG1.AcadFileVersion = ksAutoCadFileVersionEnum.ksAutocad_v18;
                        break;
                    case "v2007":
                        DWG1.AcadFileVersion = ksAutoCadFileVersionEnum.ksAutocad_v21;
                        break;
                    case "v2010":
                        DWG1.AcadFileVersion = ksAutoCadFileVersionEnum.ksAutocad_v24;
                        break;
                    case "v2013":
                        DWG1.AcadFileVersion = ksAutoCadFileVersionEnum.ksAutocad_v27;
                        break;

                    default:
                        DWG1.AcadFileVersion = ksAutoCadFileVersionEnum.ksAutocad_v27;
                        break;

                }

                string outputPath = $@"{doc3D.Path}{embodimentsManager.GetCurrentEmbodimentMarking(ksVariantMarkingTypeEnum.ksVMFullMarking, false)}.dxf";

                pConverterDXF.Convert(transitPath, outputPath, 1, false); // ничего, путь до детали + наименование DXF 

                if (File.Exists(transitPath))
                {
                   File.Delete(transitPath);
                }

                NewKompasAPI.HideMessage = ksHideMessageEnum.ksHideMessageNo;
            }
            NewKompasAPI.HideMessage = ksHideMessageEnum.ksShowMessage;
            doc2D.Close(DocumentCloseOptions.kdDoNotSaveChanges);


            

            return doc2D;


        }

        
    }
}

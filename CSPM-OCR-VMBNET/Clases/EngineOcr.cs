using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenCvSharp;
using VmbNET;
using Tesseract;
using OpenCvSharp.Dnn;
using System.IO.Packaging;
using Sdcb.PaddleOCR;
using Sdcb.PaddleOCR.Models.Local;
using Sdcb.PaddleInference;

namespace CSPM_OCR_VMBNET.Clases
{
    internal class EngineOcr
    {
        #region PROPIEDADES
        private TesseractEngine? _tesseractEngine;
        private PaddleOcrAll? _paddleOcrEngine; 
        #endregion

        #region CONSTRUCTOR DE LA CLASE
        public EngineOcr()
        {
            // PaddleOCR engine
            try
            {
                var fullOcrModel = LocalFullModels.EnglishV4;
                _paddleOcrEngine = new PaddleOcrAll(fullOcrModel, PaddleDevice.Mkldnn());
                _paddleOcrEngine.AllowRotateDetection = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            // TesseractOCR Engine
            try
            {
                string testdataPath = @"C:\Users\Usuario\source\repos\CSPM-OCR-VMBNET\CSPM-OCR-VMBNET\tessdata\";
                _tesseractEngine = new TesseractEngine(testdataPath, "eng");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            } 
        }
        #endregion

        #region MÉTODOS DE LA CLASE
        /// <summary>
        /// Método de lectura de una imagen en formato compatible con TesseractOCR.
        /// </summary>
        /// <param name="imagePath">Directorio donde se almacena la imagen en formato JPG.</param>
        /// <returns>Imagen en formato Pix.</returns>
        public Pix? TessReadImageOffline(string imagePath)
        {
            if (!File.Exists(imagePath)) return null;
            Pix img = Pix.LoadFromFile(imagePath);
            return img;
        }
        /// <summary>
        /// Método de lectura de una imagen en formato compatible con PaddleOCR.
        /// </summary>
        /// <param name="imagePath">Directorio donde se almacena la imagen en formato JPG.</param>
        /// <returns>Imagen en formato Mat.</returns>
        public Mat? PaddleReadImageOffline(string imagePath)
        {
            if (!File.Exists(imagePath)) return null;
            Mat img = Cv2.ImRead(imagePath, ImreadModes.Color);
            return img;
        }

        /// <summary>
        /// Método de ejecución del motor TesseractOCR en offline.
        /// </summary>
        /// <param name="image">Imagen en formato Pix.</param>
        /// <returns>Texto reconocido en la imagen introducida.</returns>
        public Page? TessProcessImage(Pix? image)
        {
            if (_tesseractEngine == null) return null;
            var page = _tesseractEngine.Process(image);

            return page;
        }

        /// <summary>
        /// Método de ejecución del motor PaddleOCR en offline.
        /// </summary>
        /// <param name="image">Imagen en formato Mat (compatible con OpenCV).</param>
        /// <returns>Texto reconocido en la imagen introducida con un score mayor de 0.8.</returns>
        public string? PaddleProcessImage(Mat? image)
        {
            if (_paddleOcrEngine == null) return null;
            PaddleOcrResult result = _paddleOcrEngine.Run(image);

            StringBuilder ocrResultBuilder = new StringBuilder();
            
            foreach (PaddleOcrResultRegion region in result.Regions)
            {
                if (region.Score > 0.8)
                {
                    ocrResultBuilder.AppendLine(region.Text);   
                }
            }

            string ocrResult = ocrResultBuilder.ToString();

            return ocrResult;
        }
        #endregion
    }
}

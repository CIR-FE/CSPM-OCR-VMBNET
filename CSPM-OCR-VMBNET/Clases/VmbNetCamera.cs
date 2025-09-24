using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VmbNET;
using OpenCvSharp;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using static VmbNET.IFrame;

namespace CSPM_OCR_VMBNET.Clases
{
    internal class VmbNetCamera
    {
        #region PROPIEDADES
        // Campos privados para gestionar el estado interno
        private IVmbSystem _vmbSystem;
        private IOpenCamera? _openCamera;
        private IPersistableFeatureContainer? _persistableFeatureContainer;
        private bool _disposed = false;

        // Propiedades públicas que se establecen en el constructor
        public bool isOpen => _openCamera != null;
        #endregion

        #region CONSTRUCTOR DE LA CLASE
        // El constructor prepara el objeto
        public VmbNetCamera()
        {
            // Arranca el motor Vimba X
            try
            {
                _vmbSystem = IVmbSystem.Startup();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al inicializar el sistema Vimba", ex);
            }
        }
        #endregion

        #region MÉTODOS DE LA CÁMARA
        /// <summary>
        /// Método de conexón de la cámara a través de su ID o número de serie.
        /// </summary>
        /// <param name="cameraID">ID o número de serie de la cámara.</param>
        /// <returns>null si se produce cualquier error en el proceso; _openCamera (objeto IOpenCamera) si finaliza con éxito.</returns>
        public IOpenCamera? OpenCameraByID(string cameraID)
        {
            _openCamera = _vmbSystem.OpenCameraByID(cameraID);
            if (_openCamera != null)
            {
                OnCameraIsConnected(new()); ;
            }
            else
            {
                OnCameraConnectionFailed(cameraID);
            }
            // IOpenCamera implementa IPersistableFeatureContainer
            Thread.Sleep(100);
            _persistableFeatureContainer = _openCamera as IPersistableFeatureContainer;
            return _openCamera;
        }

        /// <summary>
        /// Desconecta la cámara y libera los recursos asociados.
        /// <param name="cameraID">ID o número de serie de la cámara.</param>
        /// </summary>
        public void CloseCamera(string cameraID)
        {
            if (!isOpen)
            {
                OnCameraConnectionFailed(cameraID);
            }
            
            _openCamera?.Close();

            OnCameraDisconnected(new());
        }

        /// <summary>
        /// Carga los parámetros de la cámara desde un fichero XML.
        /// <param name="cameraID">ID o número de serie de la cámara.</param>
        /// <param name="xmlCameraParamsPath">Directorio donde se almacena el fichero XML.</param>
        /// </summary>
        public void LoadCameraParameters(string xmlCameraParamsPath, string cameraID)
        {
            if (!isOpen)
                OnCameraConnectionFailed(cameraID);

            if (!File.Exists(xmlCameraParamsPath))
                OnFileNotFound(xmlCameraParamsPath);

            _persistableFeatureContainer?.LoadSettings(xmlCameraParamsPath);
        }

        /// <summary>
        /// Guarda los parámetros de la cámara en un fichero XML.
        /// <param name="cameraID">ID o número de serie de la cámara.</param>
        /// <param name="xmlCameraParamsPath">Directorio donde se almacena el fichero XML.</param>
        /// </summary>
        public void SaveCameraParameters(string xmlCameraParamsPath, string cameraID)
        {
            if (!isOpen)
                    OnCameraConnectionFailed(cameraID);

            if (!File.Exists(xmlCameraParamsPath))
                OnFileNotFound(xmlCameraParamsPath);

            // Obtiene el timestamp.
            string now = DateTime.Now.ToString("yyyy-MM-dd");

            // Guarda los parámetros con el timestamp como nombre de archivo.
            var xmlFileCameraParamsPath = xmlCameraParamsPath + now + ".xml";

            _persistableFeatureContainer?.SaveSettings(xmlFileCameraParamsPath);

        }

        /// <summary>
        /// Método de captura de una única imagen con la cámara abierta.
        /// </summary>
        /// <param name="cameraID">ID o número de serie de la cámara.</param>
        /// <returns>null si se produce cualquier error en el proceso; frame (objeto IFrame) si captura con éxito.</returns>
        public IFrame? CaptureImage(string cameraID)
        {
            if (!isOpen)
            {
                OnCameraConnectionFailed(cameraID);
            }

            var frame = _openCamera?.AcquireSingleImage(TimeSpan.FromMilliseconds(3000));

            if (frame == null || frame.FrameStatus != IFrame.FrameStatusValue.Completed) {
                EventArgs e = new EventArgs();
                OnCaptureFailed(new());
            }
            return frame;
        }

        /// <summary>
        /// Método de conversión de IFrame a Mat (imagen compatible con OpenCV).
        /// </summary>
        /// <param name="frame">Frame capturado por la cámara.</param>
        /// <returns>null si se produce cualquier error en el proceso; imageMat (objeto Mat) si convierte con éxito.</returns>
        public Mat? ConvertToOpenCV(IFrame frame)
        {
            // Determine Mat type based on the pixel format
            MatType matType;

            switch (frame.PixelFormat)
            {
                case IFrame.PixelFormatValue.Mono8:
                    matType = MatType.CV_8UC1;
                    break;
                case IFrame.PixelFormatValue.BGR8:
                    matType = MatType.CV_8UC3;
                    break;
                default:
                    // Formato no soportado
                    OnIncompatiblePixelFormat(new());
                    return null;
            }

            // Construct the image in OpenCV format
            var imageMat = Mat.FromPixelData((int)frame.Height, (int)frame.Width, matType, frame.ImageData);
            return imageMat.Clone();
        }

        /// <summary>
        /// Método de conversión a formato JPG.
        /// </summary>
        /// <param name="imageMat">Imagen capturada por la cámara en formato OpenCV.</param>
        /// <returns>null si se produce cualquier error en el proceso; imageBytes si convierte con éxito.</returns>
        public byte[]? ConvertToJpg(Mat? imageMat)
        {
            if (imageMat == null) return null;

            Cv2.ImEncode(".jpg", imageMat, out byte[] imageBytes, new int[] { (int)ImwriteFlags.JpegQuality, 90 });
            return imageBytes;
        }

        /// <summary>
        /// Método de guardado de la imagen capturada por la cámara en formato JPG.
        /// </summary>
        /// <param name="imageJpg">Imagen capturada por la cámara en formato JPG.</param>
        /// <param name="imagePath">Directorio donde se guardan las imágenes.</param>
        public void SaveImage(byte[]? imageJpg, string imagePath)
        {
            // Obtiene el timestamp.
            string now = DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss");

            // Comprueba que el directorio sea accesible.
            if (!File.Exists(imagePath))
                OnFileNotFound(imagePath);

            // Guarda la imagen con el timestamp como nombre de archivo.
            var jpgPath = imagePath + now + ".jpg";
            if (imageJpg != null)
            {
                File.WriteAllBytes(jpgPath, imageJpg);
            } 
        }
        #endregion

        #region [EVENTOS DE CLASE]
        /// <summary>
        /// Lanza el evento <see cref="CameraConnected"/> cuando la cámara se conecta correctamente.
        /// </summary>
        /// <param name="e">Argumentos del evento (vacío en este caso).</param>
        private void OnCameraIsConnected(EventArgs e) => CameraIsConnected?.Invoke(this, e);

        /// <summary> Lanza el evento <see cref="CameraConnectionFailed"/> si la cámara no está accesible. </summary>
        /// <param name="cameraID">ID o número de serie de la cámara fallida.</param>
        protected virtual void OnCameraConnectionFailed(string cameraID) => CameraConnectionFailed?.Invoke(this, cameraID);

        /// <summary> Lanza el evento <see cref="CameraDisconnected"/> cuando la cámara se desconecta.</summary>
        /// <param name="e">Argumentos del evento (vacío en este caso).</param>
        private void OnCameraDisconnected(EventArgs e) => CameraDisconnected?.Invoke(this, e);

        /// <summary> Lanza el evento <see cref="OnLoadParametersFailed"/> cuando no se puede cargar el fichero XML de parámetros.</summary>
        /// <param name="xmlCameraParamsPath">Directorio del fichero XML de parámetros.</param>
        private void OnFileNotFound(string path) => FileNotFound?.Invoke(this, path);

        /// <summary> Lanza el evento <see cref="OnCaptureFailed"/> cuando ocurre un error en la captura de imagen.</summary>
        /// <param name="e">Argumentos del evento (vacío en este caso).</param>
        private void OnCaptureFailed(EventArgs e) => CaptureFailed?.Invoke(this, e);

        /// <summary> Lanza el evento <see cref="OnIncompatiblePixelFormat"/> cuando el formato de pixel de la cámara no es compatible con OpenCV.</summary>
        /// <param name="e">Argumentos del evento (vacío en este caso).</param>
        private void OnIncompatiblePixelFormat(EventArgs e) => IncompatiblePixelFormat?.Invoke(this, e);

        /// <summary> Evento que se produce cuando la cámara se conecta correctamente y está lista para usarse. </summary>
        public event EventHandler<EventArgs>? CameraIsConnected;

        /// <summary> Evento que se produce cuando la conexión con la cámara se pierde o se cierra manualmente. </summary>
        public event EventHandler<EventArgs>? CameraDisconnected;

        /// <summary>
        /// Se lanza cuando se han agotado todos los intentos de conexión sin éxito.
        /// <br/>Contiene el identificador de la cámara fallida como argumento.
        /// </summary>
        public event EventHandler<string>? CameraConnectionFailed;

        /// <summary> Se lanza cuando la operación de carga de parámetros falla por archivo no encontrado o fallo en el proceso. </summary>
        /// <br/>Contiene el directorio donde se encuentra el archivo como argumento.
        public event EventHandler<string>? FileNotFound;

        /// <summary> Se lanza cuando la operación de captura de imagen es errónea o incompleta. </summary>
        public event EventHandler<EventArgs>? CaptureFailed;

        /// <summary> Se lanza cuando el formato de pixel de la imagen de la cámara no es compatible con OpenCV. </summary>
        public event EventHandler<EventArgs>? IncompatiblePixelFormat;

        #endregion
    }
}

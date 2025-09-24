using CSPM_OCR_VMBNET.Clases;
using Microsoft.Extensions.Logging;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System;
using VmbNET;
using System.ComponentModel;
using OpenCvSharp.Text;
using OpenCvSharp;

namespace CSPM_OCR_VMBNET
{
    public partial class Form1 : Form
    {
        #region CAMPOS PRIVADOS
        // Campos privados vinculados a los motores OCR
        private EngineOcr _engineOcr;
        private string? _paddleOcrResult;

        // Campos privados vinculados a la cámara
        private VmbNetCamera _alviumVmbNet;
        private IOpenCamera? _openCamera;
        private bool _isOpen = false;
        private bool _paramsLoaded = false;

        // Campos privados vinculados al gestor del JSON
        private JsonDataManager _jsonDataManager;
        private Dictionary<string, string> _fieldDefinitions;
        #endregion

        #region CONSTRUCTOR
        public Form1()
        {
            _alviumVmbNet = new VmbNetCamera();
            _engineOcr = new EngineOcr();

            _fieldDefinitions = new Dictionary<string, string>
            {
                { "timestamp", ""},
                { "ODF", "" },
                { "OCR", "" },
                { "file_name", "" },
            };

            // Directorio del fichero JSON por defecto
            string jsonFilePath = @"C:\Users\Usuario\source\repos\CSPM-OCR-VMBNET\CSPM-OCR-VMBNET\App\Files\test-ocr.json";

            // Inicializar el gestor JSON
            _jsonDataManager = new JsonDataManager(jsonFilePath, _fieldDefinitions);

            InitializeComponent();
        }
        #endregion

        /// <summary>
        /// Evento de formulario: inicialización en modo offline y con el ID de la cámara prestablecido.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_Shown(object sender, EventArgs e)
        {
            comboBoxMode.SelectedIndex = 0;
            textBoxCameraId.Text = "DEV_000A471413BC";
            _isOpen = false;
            _paramsLoaded = false;
        }

        /// <summary>
        /// Evento de click en botón: selección del directorio que aloja el fichero XML de parámetros de la cámara.
        /// </summary>
        private void buttonXmlPath_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
                openFileDialog.Title = "Select Camera Parameters XML File";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    textBoxXmlPath.Text = openFileDialog.FileName;
                }
            }
        }

        /// <summary>
        /// Evento de click en botón: selección del directorio que aloja el fichero JPG de la imagen en modo offline.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonImagePath_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "JPG Files (*.jpg)|*.jpg|All Files (*.*)|*.*";
                openFileDialog.Title = "Select Test Image JPG File";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    textBoxImagePath.Text = openFileDialog.FileName;
                }
            }
        }

        /// <summary>
        /// Evento de click en botón: inicio del funcionamiento de la tecnología OCR en modo online u offline.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonRun_Click(object sender, EventArgs e)
        {

            // Dispose previous image safely
            pictureBoxImage.Image?.Dispose();
            pictureBoxImage.Image = null;

            // Offline mode
            if (comboBoxMode.SelectedIndex == 0)
            {
                pictureBoxImage.SizeMode = PictureBoxSizeMode.Zoom;

                // Load image from disk into memory, not locking the file
                using (var ms = new MemoryStream(File.ReadAllBytes(textBoxImagePath.Text)))
                {
                    pictureBoxImage.Image = Image.FromStream(ms);
                }
                logger.AddLog("JPG image read correctly.");

                var tessImage = _engineOcr.TessReadImageOffline(textBoxImagePath.Text);
                logger.AddLog("Image on Pix format.");
                var resultTess = _engineOcr.TessProcessImage(tessImage);
                if (resultTess != null)
                {
                    textBoxOcrResult.Text = resultTess.GetText();
                }
                logger.AddLog("Offline Tesseract OCR done.");
                tessImage?.Dispose();
                resultTess?.Dispose();

                var paddleImage = _engineOcr.PaddleReadImageOffline(textBoxImagePath.Text);
                logger.AddLog("Image on Mat format.");
                _paddleOcrResult = _engineOcr.PaddleProcessImage(paddleImage);
                textBoxPaddleResult.Text = _paddleOcrResult;
                logger.AddLog("Offline Paddle OCR done.");
                paddleImage?.Dispose();
            }
            // Online mode
            else
            {
                if (_isOpen == true)
                {
                    if (_paramsLoaded != true)
                    {
                        logger.AddLog("Warning, params not loaded.");
                    }

                    var frame = _alviumVmbNet.CaptureImage(textBoxCameraId.Text);

                    if (frame != null)
                    {
                        logger.AddLog($"Frame captured by camera: {textBoxCameraId.Text}.");

                        // Convert frame to Mat (OpenCV format).
                        var openCvImage = _alviumVmbNet.ConvertToOpenCV(frame);
                        logger.AddLog("Frame converted to OpenCV image.");

                        // Convert Mat to JPG format.
                        var imageBytes = _alviumVmbNet.ConvertToJpg(openCvImage);
                        logger.AddLog("Frame converted to JPG format.");

                        // Save image with the timestamp name.
                        var imagePath = @"C:\Users\Usuario\source\repos\CSPM-OCR-VMBNET\CSPM-OCR-VMBNET\App\Files\images\";
                        _alviumVmbNet.SaveImage(imageBytes, imagePath);

                        logger.AddLog("OpenCV image converted to JPEG and saved.");

                        // Load into PictureBox **from memory** to avoid locking the file
                        if (imageBytes != null)
                        {
                            using (var ms = new MemoryStream(imageBytes))
                            {
                                pictureBoxImage.Image = Image.FromStream(ms);
                                pictureBoxImage.SizeMode = PictureBoxSizeMode.Zoom;
                            }
                            logger.AddLog("Captured image displayed on app.");
                        }
                        else
                        {
                            logger.AddLog("Error on the processing image method.");
                        }

                        // Run PaddleOCR
                        if (openCvImage != null)
                        {
                            var resultPaddle = _engineOcr.PaddleProcessImage(openCvImage);
                            textBoxPaddleResult.Text = resultPaddle;
                            logger.AddLog("Online Paddle OCR done.");
                        }
                    }
                }
            }

            if (_paddleOcrResult == null)
            {
                _paddleOcrResult = "Code not found";
            }
            var fieldValues = new Dictionary<string, string>
            {
                { "timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm") },
                { "ODF", textBoxOdf.Text},
                { "OCR", _paddleOcrResult},
                { "file_name", textBoxJsonFile.Text },
            };

            var updatedJson = _jsonDataManager.AddDataToJson(textBoxJsonFile.Text, fieldValues);
            logger.AddLog("JSON udpated with new OCR results.");

            _jsonDataManager.SaveJson(textBoxJsonFile.Text, updatedJson);
            logger.AddLog("JSON with OCR results saved.");
        }

        /// <summary>
        /// Cambio de opción en la combobox: habilita o inhabilitas las opciones relacionadas con el modo seleccionado.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void comboBoxMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            string? selectedMode = comboBoxMode.SelectedItem?.ToString();

            // Revisa si el valor es el que quieres para mostrar los controles
            if (selectedMode == "Offline")
            {
                // MODO OFFLINE

                // XML PATH label, textbox y button.
                label3.Visible = false;
                label3.Enabled = false;

                textBoxXmlPath.Visible = false;
                textBoxXmlPath.Enabled = false;

                buttonXmlPath.Enabled = false;
                buttonXmlPath.Visible = false;

                // Control camera buttones
                buttonConnect.Enabled = false;
                buttonConnect.Visible = false;

                buttonDisconnect.Enabled = false;
                buttonDisconnect.Visible = false;

                buttonLoadParams.Visible = false;
                buttonLoadParams.Enabled = false;

                buttonSaveParams.Visible = false;
                buttonSaveParams.Enabled = false;

                // Image PATH label, textbox y button.
                label5.Visible = true;
                label5.Enabled = true;

                textBoxImagePath.Visible = true;
                textBoxImagePath.Enabled = true;

                buttonImagePath.Visible = true;
                buttonImagePath.Enabled = true;

                // Camera ID textbox.
                label2.Visible = false;
                label2.Enabled = false;

                textBoxCameraId.Visible = false;
                textBoxCameraId.Enabled = false;
            }
            else
            {
                // MODO ONLINE

                // XML PATH label, textbox y button.
                label3.Visible = true;
                label3.Enabled = true;

                textBoxXmlPath.Visible = true;
                textBoxXmlPath.Enabled = true;

                buttonXmlPath.Enabled = true;
                buttonXmlPath.Visible = true;

                // Control camera buttones
                buttonConnect.Enabled = true;
                buttonConnect.Visible = true;

                buttonDisconnect.Enabled = true;
                buttonDisconnect.Visible = true;

                buttonLoadParams.Visible = true;
                buttonLoadParams.Enabled = true;

                buttonSaveParams.Visible = true;
                buttonSaveParams.Enabled = true;

                // Image PATH label, textbox y button.
                label5.Visible = false;
                label5.Enabled = false;

                textBoxImagePath.Visible = false;
                textBoxImagePath.Enabled = false;

                buttonImagePath.Visible = false;
                buttonImagePath.Enabled = false;

                // Camera ID textbox.
                label2.Visible = true;
                label2.Enabled = true;

                textBoxCameraId.Visible = true;
                textBoxCameraId.Enabled = true;
            }
        }

        /// <summary>
        /// Evento de click en botón: guarda los parámetros en un fichero XML con el timestamp como nombre.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonSaveParams_Click(object sender, EventArgs e)
        {
            if (_openCamera != null)
            {
                _alviumVmbNet.SaveCameraParameters(textBoxXmlPath.Text, textBoxCameraId.Text);
                logger.AddLog($"Settings saved: {textBoxXmlPath.Text}");
            }
        }

        /// <summary>
        /// Evento de click en botón: carga los parámetros del fichero XML seleccionado.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonLoadParams_Click(object sender, EventArgs e)
        {
            if (_openCamera != null)
            {
                _alviumVmbNet.LoadCameraParameters(textBoxXmlPath.Text, textBoxCameraId.Text);
                logger.AddLog($"Settings loaded: {textBoxXmlPath.Text}");
                _paramsLoaded = true;
            }
        }

        /// <summary>
        /// Evento de click en botón: conecta la cámara a través de su ID.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonConnect_Click(object sender, EventArgs e)
        {
            _openCamera = _alviumVmbNet.OpenCameraByID(textBoxCameraId.Text);
            if (_openCamera != null)
            {
                logger.AddLog($"Camera {textBoxCameraId.Text} openned.");
                _isOpen = true;
            }
        }

        /// <summary>
        /// Evento de click en botón: desconecta la cámara.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonDisconnect_Click(object sender, EventArgs e)
        {
            if (_isOpen == true)
            {
                _alviumVmbNet.CloseCamera(textBoxCameraId.Text);
                logger.AddLog($"Camera {textBoxCameraId.Text} closed.");
                _isOpen = false;
                _paramsLoaded = false;
            }
        }

        /// <summary>
        /// Evento de click en botón: busca el directorio de almacenamiento del JSON.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonBrowseJsonPath_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*";
                openFileDialog.Title = "Select Log JSON File";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    textBoxJsonFile.Text = openFileDialog.FileName;
                }
            }
        }
    }
}


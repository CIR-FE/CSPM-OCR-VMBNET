using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CSPM_OCR_VMBNET.Clases
{
    internal class JsonDataManager
    {
        private readonly string _jsonFilePath;
        private Dictionary<string, string> _fieldDefinitions;

        #region PROPIEDADES
        public Dictionary<string, string> FieldDefinitions
        {
            get { return _fieldDefinitions; }
            set { _fieldDefinitions = value ?? new Dictionary<string, string>(); }
        }
        #endregion

        #region CONSTRUCTOR DE LA CLASE
        // Constructor que recibe la ruta del archivo JSON
        public JsonDataManager(string jsonFilePath, Dictionary<string, string> fieldDefinitions)
        {
            _jsonFilePath = jsonFilePath;
            _fieldDefinitions = fieldDefinitions ?? new Dictionary<string, string>();
        }
        #endregion

        #region MÉTODOS DE CLASE
        /// <summary>
        /// Crea un nuevo registro combinando los valores proporcionados con las definiciones de campos.
        /// Si un campo no tiene valor asignado, se usa el valor por defecto definido.
        /// </summary>
        /// <param name="fieldValues">Diccionario con los valores de los campos a incluir en el registro.</param>
        /// <returns>Diccionario que representa el nuevo registro completo.</returns>
        private Dictionary<string, string> CreateRecordFromDefinitions(Dictionary<string, string> fieldValues)
        {
            var newRecord = new Dictionary<string, string>();

            foreach (var fieldDefinition in _fieldDefinitions)
            {
                string fieldKey = fieldDefinition.Key;
                string defaultValue = fieldDefinition.Value;

                // Si el valor está proporcionado, usarlo; si no, usar el valor por defecto
                if (fieldValues.TryGetValue(fieldKey, out string? providedValue) && !string.IsNullOrEmpty(providedValue))
                {
                    newRecord[fieldKey] = providedValue;
                }
                else
                {
                    newRecord[fieldKey] = defaultValue;
                }
            }

            return newRecord;
        }

        /// <summary>
        /// Agrega un nuevo registro al archivo JSON existente (o crea uno nuevo si no existe)
        /// y devuelve el contenido actualizado en formato JSON.
        /// </summary>
        /// <param name="fileName">Nombre o ruta del archivo de origen asociado al registro.</param>
        /// <param name="fieldValues">Diccionario con los valores de los campos a agregar.</param>
        /// <returns>Contenido actualizado del archivo en formato JSON.</returns>
        public string AddDataToJson(string fileName, Dictionary<string, string> fieldValues)
        {
            List<Dictionary<string, string>> dataList;

            // Leer el archivo JSON existente si existe
            if (File.Exists(_jsonFilePath))
            {
                string existingJson = File.ReadAllText(_jsonFilePath);
                dataList = JsonSerializer.Deserialize<List<Dictionary<string, string>>>(existingJson)
                            ?? new List<Dictionary<string, string>>();
            }
            else
            {
                dataList = new List<Dictionary<string, string>>();
            }

            // Crear nuevo registro
            var newRecord = CreateRecordFromDefinitions(fieldValues);

            // Agregar el nuevo registro a la lista
            dataList.Add(newRecord);

            // Serializar a JSON con formato bonito
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string updatedJson = JsonSerializer.Serialize(dataList, options);

            return updatedJson;
        }

        /// <summary>
        /// Guarda el contenido de un JSON en la ruta de archivo especificada.
        /// </summary>
        /// <param name="jsonFilePath">Ruta completa donde se almacenará el archivo JSON.</param>
        /// <param name="updatedJson">Contenido del JSON a guardar.</param>
        public void SaveJson(string jsonFilePath, string updatedJson)
        {
            // Guardar el JSON actualizado
            File.WriteAllText(_jsonFilePath, updatedJson);
        }
        #endregion
    }
}

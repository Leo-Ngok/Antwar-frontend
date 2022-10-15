using System.Threading.Tasks;
using UnityEngine;
using Newtonsoft.Json;

namespace Helper
{
    public static class Utilities
    {
        public static void NotImplMsg(string classname, string method)
        {
            Debug.LogError(classname + "::" + method + " called without implementations");
        }

        public async static Task PlaceHolderTask(string classname, string method)
        {
            await new Task(() =>
            {
                NotImplMsg(classname, method);
            });
        }

        /// <summary>
        /// Convert C# object instances to JSON string
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="jsonObject"></param>
        /// <returns></returns>
        public static string Serialize<T>(T jsonObject)
        {
            // TODO: implement!
            // TODO: Make sure base fields are serialized for derived types.
            return JsonConvert.SerializeObject(jsonObject);
        }

        /// <summary>
        /// Convert JSON string to C# object instances.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="json"></param>
        /// <returns></returns>
        public static T Deserialize<T>(string json)
        {
            // TODO: convert json string (array) to C# instances
            // May need special treatments if it is an array.
            // TODO: Make sure base fields are deserialized for derived types.
            return JsonConvert.DeserializeObject<T>(json);
        }

        /// <summary>
        /// Decode a base-64 token to human-readable string
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public static string Decode(string token)
        {
            // TODO: implement!
            if (token == null || token == "")
            {
                return "";
            }
            byte[] bytes = System.Convert.FromBase64String(token);
            return System.Text.Encoding.UTF8.GetString(bytes);
        }

        /// <summary>
        /// Encode human-readable string to base-64 token
        /// </summary>
        /// <param name="buffer"></param>
        /// <returns></returns>
        public static string Encode(string buffer)
        {
            // TODO: implement!
            if (buffer == null ||buffer == "")
            {
                return "";
            }
            byte[] bytes = System.Text.Encoding.UTF8.GetBytes(buffer);
            return System.Convert.ToBase64String(bytes);
        }

        /// <summary>
        /// Convert abstract integer coordinate to concrete coordinate on screen.
        /// </summary>
        /// <param name="point">The abstract coordinate</param>
        /// <returns></returns>
        public static Vector3 FromAbsCoordinate(Point point)
        {
            // TODO: implement!
            return default;
        }

        /// <summary>
        /// Inverse function of FromAbsCoordinate.
        /// </summary>
        /// <param name="vectorPos">Concrete coordinate, usually correspond to mouse position</param>
        /// <returns></returns>
        public static Point ToAbsCoordinate(Vector3 vectorPos)
        {
            // TODO: Implement
            return default;
        }
    }
}


using System.Threading.Tasks;
using UnityEngine;
using Newtonsoft.Json;

namespace Helper
{
    public static class Utilities
    {
        public static double side_length = 100;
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
            int x = point.X;
            int y = point.Y;
            Vector3 position = new Vector3((float)(1.732*side_length * x-((y % 2 == 0) ? 0: 1.732 / 2 * side_length)), (float)(1.5 * side_length * y), 0f);
            return position;
        }

        /// <summary>
        /// Inverse function of FromAbsCoordinate.
        /// </summary>
        /// <param name="vectorPos">Concrete coordinate, usually correspond to mouse position</param>
        /// <returns></returns>
        public static Point ToAbsCoordinate(Vector3 vectorPos)
        {
            // TODO: Implement
            int y = (int)vectorPos.x/ (int)(1.5*side_length);
            int x;
            if (y % 2 == 0)
            {
                x = (int)vectorPos.x / (int)(1.732 * side_length);
            }
            else
            {
                x = (int)(vectorPos.x - 1.732 / 2 * side_length) / (int)(1.732 * side_length);
            }
            Point point = new Point();
            point.X = x;
            point.Y = y;
            return point;
        }
    }
}


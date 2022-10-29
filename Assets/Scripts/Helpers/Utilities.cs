using System.Threading.Tasks;
using UnityEngine;
using Newtonsoft.Json;
using System;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;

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
            byte[] bytes = Convert.FromBase64String(token);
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
            if (buffer == null || buffer == "")
            {
                return "";
            }
            byte[] bytes = System.Text.Encoding.UTF8.GetBytes(buffer);
            return Convert.ToBase64String(bytes);
        }

        /// <summary>
        /// Convert abstract integer coordinate to concrete coordinate on screen.
        /// </summary>
        /// <param name="point">The abstract coordinate</param>
        /// <param name="converter">Converter function from abstract cell coordinate to world coordinate</param>
        /// <returns></returns>
        public static Vector3 FromAbsCoordinate(Point point, Tilemap tilemap)
        {
            // TODO: implement!
            Vector3Int abstractPos = new Vector3Int((point.y % 2 == 0) ? 14 - point.x : 15 - point.x, point.y - 15, 0);

            return tilemap.CellToWorld(abstractPos);
        }

        /// <summary>
        /// Inverse function of FromAbsCoordinate.
        /// </summary>
        /// <param name="vectorPos">Concrete coordinate, usually correspond to mouse position</param>
        /// <returns></returns>
        public static Point ToAbsCoordinate(Vector3 vectorPos, Tilemap tilemap)
        {
            // TODO: Implement
            return default;
        }

        public static Vector3Int ClickGetCellPos(Tilemap tilemap)
        {
            var worldPoint = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            Debug.Log("Concrete position: " + worldPoint);
            var tpos = tilemap.WorldToCell(worldPoint);
            tpos.z = 0;
            Debug.Log("Abstract position: " + tpos);
            var tile = tilemap.GetTile(tpos);
            if (tile)
            {
                return tpos;
            }
            else
            {
                return new Vector3Int(100, 100, 0);
            }
        }
    }
}


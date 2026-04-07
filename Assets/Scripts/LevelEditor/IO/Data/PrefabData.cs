using System;

namespace LevelEditor.IO.Data
{
    [Serializable]
    public class PrefabData
    {
        public string prefabName;
        public float x, y, z;
        public float rotX, rotY, rotZ, rotW;
    }
}
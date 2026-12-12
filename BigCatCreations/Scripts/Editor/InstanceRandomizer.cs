using UnityEditor;
using UnityEngine;

namespace BigCatCreations
{
    public class InstanceRandomizer : EditorWindow
    {
        private bool _randomizeRotation = true;
        private bool _randomizeScale = true;
        private bool _enableFlipping = false;   // XZ axis only

        private bool _preserveRotation = false; // Preserves the initial rotation, and adds randomized rotation to that initial rotation
        private bool _preserveScale = false;    // Preserves the initial scale, and multiplies the randomized scale by the initial scale

        private Vector3 minRotation = new Vector3(-2f, -360f, -2f); // Default minimum random rotation
        private Vector3 maxRotation = new Vector3(2f, 360f, 2f);    // Default maximum random rotation

        private Vector3 minScale = new Vector3(0.8f, 0.8f, 0.8f);   // Default minimum random scale
        private Vector3 maxScale = new Vector3(1.2f, 1.2f, 1.2f);   // Default maximum random scale

        [MenuItem("BigCatCreations/Instance Randomizer")]
        static void Init()
        {
            GetWindow<InstanceRandomizer>("Instance Randomizer");
        }

        private void OnGUI()
        {
            // Baked in presets >> Probably a better way to do this
            EditorGUILayout.LabelField("Presets", EditorStyles.boldLabel);
            EditorGUILayout.BeginHorizontal();
            if(GUILayout.Button("Tree")) // Tree Preset (slight angular variation, with plenty of height variation)
            {
                _randomizeRotation = true; _randomizeScale = true; _preserveRotation = false; _preserveScale = false;
                minRotation = new Vector3(-2f, -360f, -2f);  maxRotation = new Vector3(2f, 360f, 2f);
                minScale = new Vector3(0.8f,0.8f,0.8f); maxScale = new Vector3(1.2f,1.6f,1.2f);
                _enableFlipping = true;
            }
            if (GUILayout.Button("Bush")) // Bush Preset (more angular variation, and less height variation)
            {
                _randomizeRotation = true; _randomizeScale = true; _preserveRotation = false; _preserveScale = false;
                minRotation = new Vector3(-5f, -360f, -5f); maxRotation = new Vector3(5f, 360f, 5f);
                minScale = new Vector3(0.8f, 0.8f, 0.8f); maxScale = new Vector3(1.2f, 1.2f, 1.2f);
                _enableFlipping = true;
            }
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Knicknacks")) // Things on flat surfaces that you want to randomzie the rotation of
            {
                _randomizeRotation = true; _randomizeScale = true; _preserveRotation = true; _preserveScale = true;
                minRotation = new Vector3(0f, -30f, 0f); maxRotation = new Vector3(0f, 30f, 0f);
                minScale = new Vector3(1.0f, 1.0f, 1.0f); maxScale = new Vector3(1.0f, 1.0f, 1.0f);
                _enableFlipping = true;
            }
            if (GUILayout.Button("Texts")) // Things on flat surfaces that cannot be flipped that you want to randomzie the rotation of
            {
                _randomizeRotation = true; _randomizeScale = false; _preserveRotation = true; _preserveScale = true;
                minRotation = new Vector3(0f, -30f, 0f); maxRotation = new Vector3(0f, 30f, 0f);
                minScale = new Vector3(1.0f, 1.0f, 1.0f); maxScale = new Vector3(1.0f, 1.0f, 1.0f);
                _enableFlipping = false;
            }
            if (GUILayout.Button("Fixtures")) // Slight level of rotation of an object being placed back slightly wrong
            {
                _randomizeRotation = true; _randomizeScale = false; _preserveRotation = true; _preserveScale = true;
                minRotation = new Vector3(0f, -5f, 0f); maxRotation = new Vector3(0f, 5f, 0f);
                minScale = new Vector3(1.0f, 1.0f, 1.0f); maxScale = new Vector3(1.0f, 1.0f, 1.0f);
                _enableFlipping = false;
            }
            if (GUILayout.Button("Imperfections")) // Very slight rotation to add a touch of "noise" to the world
            {
                _randomizeRotation = true; _randomizeScale = false; _preserveRotation = true; _preserveScale = true;
                minRotation = new Vector3(0f, -1f, 0f); maxRotation = new Vector3(0f, 1f, 0f);
                minScale = new Vector3(1.0f, 1.0f, 1.0f); maxScale = new Vector3(1.0f, 1.0f, 1.0f);
                _enableFlipping = false;
            }
            EditorGUILayout.EndHorizontal();

            // Instance Rotation Settings
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Instance Rotation", EditorStyles.boldLabel);
            _randomizeRotation = EditorGUILayout.ToggleLeft("Randomize Instance Rotation?", _randomizeRotation); // Toggles the randomization of rotation
            if(_randomizeRotation) // Hides the inputs if you're not randomizing the rotation
            {
                _preserveRotation = EditorGUILayout.ToggleLeft("Preserve Rotation", _preserveRotation); // Rotates around the original rotation
                minRotation = EditorGUILayout.Vector3Field("Min Rotation", minRotation); // Minimum Rotation Limits
                maxRotation = EditorGUILayout.Vector3Field("Max Rotation", maxRotation); // Max Rotation Limits
            }

            // Instance Scale Settings
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Instance Scale", EditorStyles.boldLabel);
            _randomizeScale = EditorGUILayout.ToggleLeft("Randomize Instance Scale?", _randomizeScale); // Toggles the randomization of scale
            if(_randomizeScale) // Hides the inputs if you're not randomizing the scale
            {
                _preserveScale = EditorGUILayout.ToggleLeft("Preserve Scale", _preserveScale); // Multiplies scales together
                minScale = EditorGUILayout.Vector3Field("Min Scale", minScale); // Minimum Scale Limits
                maxScale = EditorGUILayout.Vector3Field("Max Scale", maxScale); // Max Scale Limits
                _enableFlipping = EditorGUILayout.ToggleLeft("Enable Flipping", _enableFlipping); // Enablings XZ flipping to add more variety, recommended off if objects have text
            }

            // Button that makes it go!
            EditorGUILayout.Space();
            if (GUILayout.Button("Randomize Instances")) // Button that randomizes instances!
            {
                RandomizeInstances();
            }
        }

        private void RandomizeInstances()
        {
            Debug.Log($"Randomizing Instances \n Rotation: {_randomizeRotation} >> {minRotation} to {maxRotation} \n Scale {_randomizeScale} >> {minScale} to {maxScale}");
            
            Vector3 addOriginalEuler = new Vector3(0f, 0f, 0f); // Default to no additional rotation
            Vector3 multiplyOriginalScale = new Vector3(1f, 1f, 1f); // Default to no additional scaling
            float _flippedX = 1f; // Default to no flipping on the X-axis
            float _flippedZ = 1f; // Default to no flipping on the Z-axis

            foreach (GameObject instance in Selection.gameObjects)
            {
                Undo.RecordObject(instance.transform, "Randomized Instances"); // Makes the undo work :D
                
                if(_preserveRotation) { addOriginalEuler = instance.transform.eulerAngles; } // Reads instance rotation when preserving rotation
                if(_randomizeRotation) // Only adjusts rotation values when randomizing rotation
                {
                    instance.transform.eulerAngles = new Vector3(
                        UnityEngine.Random.Range(minRotation.x, maxRotation.x),
                        UnityEngine.Random.Range(minRotation.y, maxRotation.y),
                        UnityEngine.Random.Range(minRotation.z, maxRotation.z)
                        ) + addOriginalEuler; // Adds original euler, defaults to (0,0,0) so no value added when rotation is not preserved
                }

                if(_enableFlipping) // Calculation of flipped XZ when flipping enabled
                { 
                    if(UnityEngine.Random.Range(-1f,1f) >= 0) { _flippedX = -1f; } else { _flippedX = 1f; }
                    if(UnityEngine.Random.Range(-1f,1f) >= 0) { _flippedZ = -1f; } else { _flippedZ = 1f; }
                }

                if(_preserveScale) { multiplyOriginalScale = instance.transform.localScale; } // Reads instance scale when preserving scale
                if (_randomizeScale) // Only adjusts scale when randomizing scale
                {
                    instance.transform.localScale = Vector3.Scale(new Vector3(
                        UnityEngine.Random.Range(minScale.x, maxScale.x) * _flippedX,
                        UnityEngine.Random.Range(minScale.y, maxScale.y),
                        UnityEngine.Random.Range(minScale.z, maxScale.z) * _flippedZ
                        ), multiplyOriginalScale); // Scales by original scale, defaults to (1,1,1) so no scale applied when scale not preserved
                }
            }
        }
    }
}
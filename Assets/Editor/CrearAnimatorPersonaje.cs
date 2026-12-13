using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Matatiempo.EditorTools
{
    /// <summary>
    /// Genera el Animator Controller del modo 3D (Túnel de las Puertas Selladas)
    /// con los triggers que dispara DoorEscape3DController y clips nativos.
    /// Ejecutar desde el Editor (menú o -executeMethod).
    /// </summary>
    public static class CrearAnimatorPersonaje
    {
        private const string RutaFbx =
            "Assets/Stylized NPC - Peasant Nolant/Models/Peasant Nolant(Free Version).fbx";
        private const string RutaCarpetaClips = "Assets/Animators/Clips";
        private const string RutaController = "Assets/Animators/PeasantNolant_Gameplay.controller";
        private const string RutaPrefabJugador = "Assets/Resources/Personajes/PersonajeJugador.prefab";

        [MenuItem("Matatiempo/Generar Animator del Personaje 3D")]
        public static void Ejecutar()
        {
            AnimationClip clipIdle = BuscarClipFbx("metarig|Idle");
            AnimationClip clipWalk = BuscarClipFbx("metarig|Walk");
            if (clipIdle == null || clipWalk == null)
            {
                Debug.LogError("[Matatiempo] No se encontraron los clips Idle/Walk del FBX.");
                return;
            }

            if (!AssetDatabase.IsValidFolder("Assets/Animators"))
            {
                AssetDatabase.CreateFolder("Assets", "Animators");
            }
            if (!AssetDatabase.IsValidFolder(RutaCarpetaClips))
            {
                AssetDatabase.CreateFolder("Assets/Animators", "Clips");
            }

            AnimationClip cheer = CrearClipSaltar("Cheer_Short", 0.45f, 0.28f, 0f);
            AnimationClip frustrated = CrearClipAgachar("Frustrated", 0.7f, 0.22f);
            AnimationClip defeat = CrearClipSentarse("Defeat_Sit", 1.1f, 0.62f);
            AnimationClip standUp = CrearClipLevantarse("StandUp_Ready", 0.55f, 0.62f);
            AnimationClip celebrate = CrearClipCelebrar("Celebrate_Mini", 0.9f, 0.55f);
            AnimationClip victory = CrearClipVictoria("Victory_Dance", 2.4f);

            AnimatorController controller =
                AnimatorController.CreateAnimatorControllerAtPath(RutaController);

            AnadirParametros(controller);
            AnimatorStateMachine maquina = controller.layers[0].stateMachine;

            AnimatorState estadoIdle = maquina.AddState("Idle", new Vector3(300, 0, 0));
            estadoIdle.motion = clipIdle;

            AnimatorState estadoWalk = maquina.AddState("Walk", new Vector3(300, -140, 0));
            estadoWalk.motion = clipWalk;

            AnimatorState estadoCheer = maquina.AddState("Cheer_Short", new Vector3(640, 160, 0));
            estadoCheer.motion = cheer;

            AnimatorState estadoFrustrated = maquina.AddState("Frustrated", new Vector3(640, 40, 0));
            estadoFrustrated.motion = frustrated;

            AnimatorState estadoDefeat = maquina.AddState("Defeat_Sit", new Vector3(640, -80, 0));
            estadoDefeat.motion = defeat;

            AnimatorState estadoStandUp = maquina.AddState("StandUp_Ready", new Vector3(640, -200, 0));
            estadoStandUp.motion = standUp;

            AnimatorState estadoCelebrate = maquina.AddState("Celebrate_Mini", new Vector3(960, 120, 0));
            estadoCelebrate.motion = celebrate;

            AnimatorState estadoVictory = maquina.AddState("Victory_Dance", new Vector3(960, -60, 0));
            estadoVictory.motion = victory;

            // El clip de victoria se reproduce en bucle.
            victory.wrapMode = WrapMode.Loop;

            // Transiciones desde cualquier estado por trigger.
            AnadirEntrada(maquina, estadoIdle, "Idle_Alert");
            AnadirEntrada(maquina, estadoWalk, "Run");
            AnadirEntrada(maquina, estadoCheer, "Cheer_Short");
            AnadirEntrada(maquina, estadoFrustrated, "Frustrated");
            AnadirEntrada(maquina, estadoDefeat, "Defeat_Sit");
            AnadirEntrada(maquina, estadoStandUp, "StandUp_Ready");
            AnadirEntrada(maquina, estadoCelebrate, "Celebrate_Mini");
            AnadirEntrada(maquina, estadoVictory, "Victory_Dance");

            // Retorno a Idle al terminar los one-shot.
            AnadirRetorno(maquina, estadoCheer, estadoIdle);
            AnadirRetorno(maquina, estadoFrustrated, estadoIdle);
            AnadirRetorno(maquina, estadoDefeat, estadoIdle);
            AnadirRetorno(maquina, estadoStandUp, estadoIdle);
            AnadirRetorno(maquina, estadoCelebrate, estadoIdle);

            AsignarControllerAlPrefab(controller);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Matatiempo] Animator del personaje generado: " + RutaController);
        }

        private static void AnadirParametros(AnimatorController controller)
        {
            string[] triggers =
            {
                "Idle_Alert", "Run", "Cheer_Short", "Frustrated",
                "Defeat_Sit", "StandUp_Ready", "Celebrate_Mini", "Victory_Dance"
            };

            foreach (string nombre in triggers)
            {
                controller.AddParameter(nombre, AnimatorControllerParameterType.Trigger);
            }
        }

        private static void AnadirEntrada(AnimatorStateMachine maquina, AnimatorState destino, string trigger)
        {
            AnimatorStateTransition transicion = maquina.AddAnyStateTransition(destino);
            transicion.AddCondition(AnimatorConditionMode.If, 0f, trigger);
            transicion.hasExitTime = false;
            transicion.duration = 0.15f;
            transicion.canTransitionToSelf = false;
        }

        private static void AnadirRetorno(AnimatorStateMachine maquina, AnimatorState origen, AnimatorState destino)
        {
            AnimatorStateTransition transicion = origen.AddTransition(destino);
            transicion.hasExitTime = true;
            transicion.exitTime = 1f;
            transicion.duration = 0.2f;
        }

        private static AnimationClip BuscarClipFbx(string nombre)
        {
            Object[] subAssets = AssetDatabase.LoadAllAssetsAtPath(RutaFbx);
            foreach (Object asset in subAssets)
            {
                if (asset is AnimationClip clip && clip.name == nombre)
                {
                    return clip;
                }
            }
            return null;
        }

        private static AnimationClip CrearClip(string nombre, AnimationCurve curvaY, AnimationCurve curvaRotacion)
        {
            AnimationClip clip = new AnimationClip { name = nombre };
            clip.SetCurve(string.Empty, typeof(Transform), "localPosition.y", curvaY);
            if (curvaRotacion != null)
            {
                clip.SetCurve(string.Empty, typeof(Transform), "localRotationQuaternion.y", curvaRotacion);
            }
            clip.wrapMode = WrapMode.Once;
            string ruta = $"{RutaCarpetaClips}/{nombre}.anim";
            AssetDatabase.CreateAsset(clip, ruta);
            return clip;
        }

        private static AnimationCurve Suavizar(params Keyframe[] keys)
        {
            for (int i = 0; i < keys.Length; i++)
            {
                keys[i].inTangent = 0f;
                keys[i].outTangent = 0f;
            }
            return new AnimationCurve(keys);
        }

        private static AnimationClip CrearClipSaltar(string nombre, float duracion, float altura, float rotacionY)
        {
            AnimationCurve curvaY = Suavizar(
                new Keyframe(0f, 0f),
                new Keyframe(duracion * 0.4f, altura),
                new Keyframe(duracion, 0f));
            AnimationCurve curvaRotacion = Suavizar(
                new Keyframe(0f, 0f),
                new Keyframe(duracion * 0.5f, rotacionY * 0.5f),
                new Keyframe(duracion, rotacionY));
            return CrearClip(nombre, curvaY, curvaRotacion);
        }

        private static AnimationClip CrearClipCelebrar(string nombre, float duracion, float altura)
        {
            AnimationCurve curvaY = Suavizar(
                new Keyframe(0f, 0f),
                new Keyframe(duracion * 0.25f, altura),
                new Keyframe(duracion * 0.5f, 0f),
                new Keyframe(duracion * 0.75f, altura * 0.7f),
                new Keyframe(duracion, 0f));
            AnimationCurve curvaRotacion = Suavizar(
                new Keyframe(0f, 0f),
                new Keyframe(duracion * 0.5f, 180f),
                new Keyframe(duracion, 360f));
            return CrearClip(nombre, curvaY, curvaRotacion);
        }

        private static AnimationClip CrearClipVictoria(string nombre, float duracion)
        {
            AnimationCurve curvaY = Suavizar(
                new Keyframe(0f, 0f),
                new Keyframe(duracion * 0.2f, 0.45f),
                new Keyframe(duracion * 0.4f, 0f),
                new Keyframe(duracion * 0.6f, 0.45f),
                new Keyframe(duracion * 0.8f, 0f),
                new Keyframe(duracion, 0.35f));
            AnimationCurve curvaRotacion = Suavizar(
                new Keyframe(0f, 0f),
                new Keyframe(duracion * 0.25f, 180f),
                new Keyframe(duracion * 0.5f, 360f),
                new Keyframe(duracion * 0.75f, 540f),
                new Keyframe(duracion, 720f));
            return CrearClip(nombre, curvaY, curvaRotacion);
        }

        private static AnimationClip CrearClipAgachar(string nombre, float duracion, float descenso)
        {
            AnimationCurve curvaY = Suavizar(
                new Keyframe(0f, 0f),
                new Keyframe(duracion * 0.35f, -descenso),
                new Keyframe(duracion, 0f));
            return CrearClip(nombre, curvaY, null);
        }

        private static AnimationClip CrearClipSentarse(string nombre, float duracion, float descenso)
        {
            AnimationCurve curvaY = Suavizar(
                new Keyframe(0f, 0f),
                new Keyframe(duracion * 0.5f, -descenso),
                new Keyframe(duracion, -descenso));
            return CrearClip(nombre, curvaY, null);
        }

        private static AnimationClip CrearClipLevantarse(string nombre, float duracion, float descenso)
        {
            AnimationCurve curvaY = Suavizar(
                new Keyframe(0f, -descenso),
                new Keyframe(duracion, 0f));
            return CrearClip(nombre, curvaY, null);
        }

        private static void AsignarControllerAlPrefab(AnimatorController controller)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(RutaPrefabJugador);
            if (prefab == null)
            {
                Debug.LogWarning("[Matatiempo] No se encontro el prefab del jugador en " + RutaPrefabJugador);
                return;
            }

            Animator animador = prefab.GetComponentInChildren<Animator>(true);
            if (animador == null)
            {
                Debug.LogWarning("[Matatiempo] El prefab del jugador no tiene Animator.");
                return;
            }

            animador.runtimeAnimatorController = controller;
            EditorUtility.SetDirty(animador);
            Debug.Log("[Matatiempo] Controller asignado al prefab del jugador.");
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class VirusLabBuilder
{
    public const string ScenePath = "Assets/Scenes/MainScene.unity";
    private const string MatDir = "Assets/Materials/Virus";
    private const string MeshDir = "Assets/Models/Virus";
    private const string FontDir = "Assets/Fonts";
    private const string FontPath = "Assets/Fonts/LiberationSans Cyrillic SDF.asset";
    private const string SpriteDir = "Assets/UI/Sprites";
    private const string DataDir = "Assets/Scripts/Data";

    private const float EnvelopeLength = 0.18f;
    private const float EnvelopeRadius = 0.0375f;

    private static readonly Color PanelColor = new Color(0.028f, 0.07f, 0.068f, 0.9f);
    private static readonly Color AccentColor = new Color(0.42f, 0.95f, 0.68f, 1f);
    private static readonly Color TextMainColor = new Color(0.9f, 0.97f, 0.93f, 1f);
    private static readonly Color TextMutedColor = new Color(0.58f, 0.76f, 0.7f, 1f);
    private static readonly Color ButtonNormalColor = new Color(0.065f, 0.15f, 0.135f, 0.95f);
    private static readonly Color ButtonActiveColor = new Color(0.10f, 0.52f, 0.40f, 1f);
    private static readonly Color IconNormalColor = new Color(0.62f, 0.87f, 0.78f, 1f);
    private static readonly Color LabelNormalColor = new Color(0.8f, 0.93f, 0.87f, 1f);
    private static readonly Color PanelBgDark = new Color(0.025f, 0.062f, 0.06f, 0.99f);
    private static readonly Color StatusBgColor = new Color(0.025f, 0.058f, 0.056f, 0.9f);
    private static readonly Color DotIdleColor = new Color(0.15f, 0.27f, 0.24f, 1f);

    [MenuItem("VirusLab/Пересобрать сцену")]
    public static void BuildAll()
    {
        try
        {
            BuildInternal();
            Debug.Log("VirusLabBuilder: BUILD OK");
        }
        catch (Exception e)
        {
            Debug.LogError("VirusLabBuilder: BUILD FAILED - " + e);
            throw;
        }
    }

    private static void BuildInternal()
    {
        EnsureDir(MatDir);
        EnsureDir(MeshDir);
        EnsureDir(FontDir);
        EnsureDir("Assets/UI");
        EnsureDir(SpriteDir);

        Scene scene = EditorSceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        TMP_FontAsset font = EnsureCyrillicFont();
        FixInstrumentMaterials();
        BuildMaterials(out Material matEnvelope, out Material matEnvelopeXRay, out Material matMatrix, out Material matMatrixXRay,
            out Material matSpike, out Material matN, out Material matRna, out Material matP, out Material matL,
            out Material matMembrane, out Material matCytoplasm, out Material matNucleus, out Material matReceptor, out Material matEndosome, out Material matContactGlow);

        CleanupOldAssets();
        ConfigureUrpAssets();
        OptimizeEnvironmentTextures();
        BuildEnvironment();

        Sprite icEnvelope = EnsureIconSprite("icon_part_envelope", SdEnvelopeIcon);
        Sprite icSpike = EnsureIconSprite("icon_part_spike", SdSpikeIcon);
        Sprite icMatrix = EnsureIconSprite("icon_part_matrix", SdMatrixIcon);
        Sprite icCapsid = EnsureIconSprite("icon_part_capsid", SdCapsidIcon);
        Sprite icRna = EnsureIconSprite("icon_part_rna", SdRnaIcon);
        Sprite icProteinP = EnsureIconSprite("icon_part_p", SdProteinPIcon);
        Sprite icProteinL = EnsureIconSprite("icon_part_l", SdProteinLIcon);
        Sprite icStage = EnsureIconSprite("icon_stage", SdStageIcon);

        HotspotData dEnvelope = EnsureHotspotData("Data_Envelope", "Жировая оболочка", new Color(0.40f, 0.86f, 0.72f), icEnvelope,
            "Вирус не строит оболочку сам: он забирает кусочек мембраны клетки, в которой размножался, и как бы заворачивается в неё. Эта тонкая жировая плёнка укрывает вирус снаружи: сквозь неё наружу торчат шипы, а один конец вириона остаётся плоским, поэтому частица похожа на пулю.",
            "Это липидная (жировая) оболочка. Мыло, спирт и солнечный свет разрушают жиры, поэтому вне организма вирус быстро теряет активность. Вот почему промывание раны с мылом так важно: оно помогает смыть вирус и повредить его оболочку.");

        HotspotData dSpike = EnsureHotspotData("Data_Spike", "Белок G (шипы)", new Color(1f, 0.82f, 0.35f), icSpike,
            "Шипы на поверхности — это белок G. Он работает как ключ к конкретному замку: вирус «примеряет» шипы к рецепторам клетки и цепляется только к подходящим. Так вирус закрепляется на клетке и запускает проникновение.",
            "На оболочке вируса около 400 шипов — по три молекулы белка G в каждом. Ими вирус узнаёт рецепторы нервных клеток, а когда оказывается внутри клетки в пузырьке, белок G помогает оболочкам слиться. Шипы также узнают антитела и вакцина, но их на поверхности немного, поэтому иммунитет замечает вирус не сразу.");

        HotspotData dMatrix = EnsureHotspotData("Data_Matrix", "Слой M", new Color(1f, 0.6f, 0.22f), icMatrix,
            "Белок M — внутренний каркас вируса. Он выстилает оболочку изнутри, поддерживает форму пули и удерживает внутренние компоненты на месте.",
            "Слой M участвует в сборке новых частиц: он помогает вирусу отделяться от клетки и может мешать клеточной защите. Благодаря этому вирус дольше остаётся незамеченным.");

        HotspotData dCapsid = EnsureHotspotData("Data_Capsid", "Белок N (спираль РНК)", new Color(0.6f, 0.86f, 0.35f), icCapsid,
            "Белок N плотно обхватывает РНК, как нитка — катушку, и защищает наследственную инструкцию вируса. Вместе они образуют спираль — нуклеокапсид.",
            "Одна молекула белка N закрывает примерно девять «букв» РНК. Фермент L узнаёт инструкцию только в такой упаковке, поэтому без белка N вирус не может размножаться.");

        HotspotData dRna = EnsureHotspotData("Data_RNA", "РНК", new Color(0.95f, 0.38f, 0.42f), icRna,
            "РНК — наследственная инструкция вируса, записанная задом наперёд. В ней около 12 тысяч «букв» и всего пять генов: N, P, M, G и L — по одному на каждый белок вируса.",
            "Обычная клетка не умеет читать такую РНК. Поэтому вирус приносит с собой фермент L: он переписывает инструкцию в читаемую копию, и клетка начинает производить вирусные белки.");

        HotspotData dProteinP = EnsureHotspotData("Data_ProteinP", "Белок P", new Color(0.72f, 0.55f, 1f), icProteinP,
            "Белок P — помощник вируса. Он держится рядом со спиралью РНК, помогает белку L копировать инструкцию и блокирует сигналы тревоги в заражённой клетке.",
            "Сигналы тревоги — интерфероны — первыми сообщают организму о заражении. Пока белок P их подавляет, иммунная система позже замечает вирус, и тот успевает размножиться.");

        HotspotData dProteinL = EnsureHotspotData("Data_ProteinL", "Белок L", new Color(0.95f, 0.32f, 0.32f), icProteinL,
            "Белок L — копировальный аппарат вируса. Это фермент, который переписывает РНК в читаемую копию и размножает её. Без белка L вирус не может собрать новые частицы.",
            "Белок L — самый крупный белок вируса бешенства. Поскольку без него размножение невозможно, именно на него учёные пытаются нацелить противовирусные препараты.");

        Color stageAccent = new Color(0.42f, 0.95f, 0.68f);
        EnsureHotspotData("Data_Stage1", "Вирус подплывает к клетке", stageAccent, icStage,
            "Вирус бешенства движется по нервным волокнам и приближается к поверхности нервной клетки. Его оболочка цела, шипы ещё не зацепились за рецепторы — вирус дрейфует рядом.",
            "Слева видна большая полупрозрачная клетка, справа — продолговатый вирус с жёлтыми шипами. Следите, как он подплывает к правому краю клетки, к рецепторам.");
        EnsureHotspotData("Data_Stage2", "Вирус касается клетки", stageAccent, icStage,
            "Вирус касается мембраны клетки и на мгновение задерживается. Шипы «примеряют» рецепторы на её поверхности, как ключ примеряют к замку.",
            "Если подходящих рецепторов нет, вирус может оторваться и уплыть. Если рецепторы подходят, начинается следующий этап — шипы связываются с ними.");
        EnsureHotspotData("Data_Stage3", "Шипы цепляются за рецепторы", stageAccent, icStage,
            "Белок G на концах шипов связывается с рецепторами клетки. Каждая новая связь всё прочнее удерживает вирус на поверхности.",
            "Рецепторы подсвечиваются оранжевым, а в местах связывания вспыхивают зелёные огоньки. Когда связей становится достаточно, клетка уже не может стряхнуть вирус, и начинается поглощение.");
        EnsureHotspotData("Data_Stage4", "Клетка обволакивает вирус", stageAccent, icStage,
            "Клетка пытается «съесть» вирус: её мембрана вдавливается внутрь и смыкается вокруг него. Так вирус оказывается в пузырьке — эндосоме. Этот процесс называется эндоцитозом.",
            "На клетке появляется впадина, а вокруг вируса вырастает голубой пузырёк. Внутри него вирус всё ещё окружён собственной оболочкой.");
        EnsureHotspotData("Data_Stage5", "В пузырьке становится кисло", stageAccent, icStage,
            "Внутри эндосомы кислотность растёт. При низком pH белок G меняет форму, как пружина, и притягивает оболочку вируса к оболочке пузырька. Оболочки сливаются, и содержимое вируса выходит в клетку.",
            "Виден рентгеновский слой: спираль РНК и белки внутри. Пузырёк становится оранжевым, а шипы подсвечиваются — это момент слияния оболочек.");
        EnsureHotspotData("Data_Stage6", "Спираль РНК выходит в клетку", stageAccent, icStage,
            "Нуклеокапсид — спираль РНК, обёрнутая белком N, — выскальзывает из пузырька в цитоплазму клетки. Там белок L перепишет инструкцию РНК, и клетка начнёт производить вирусные белки.",
            "Спираль РНК сдвигается влево, в глубь клетки. С этого момента клетка становится «фабрикой» вируса, а новые частицы отправятся по нервам к мозгу.");

        InfoPanel infoPanel = UnityEngine.Object.FindFirstObjectByType<InfoPanel>(FindObjectsInactive.Include);

        BuildVirus(infoPanel, matEnvelope, matEnvelopeXRay, matMatrix, matMatrixXRay,
            matSpike, matN, matRna, matP, matL, matMembrane, matCytoplasm, matNucleus, matReceptor, matEndosome, matContactGlow,
            dEnvelope, dSpike, dMatrix, dCapsid, dRna, dProteinP, dProteinL);

        SetupUI(font, out Toggle tInspect, out Toggle tXRay, out Toggle tSection, out Toggle tExplode, out Toggle tAdsorption,
            out TextMeshProUGUI statusText, out GameObject statusRoot, out Button statusButton, out Button pauseButton, out TextMeshProUGUI pauseLabel, out Button restartButton);

        WireManagers(tInspect, tXRay, tSection, tExplode, tAdsorption, statusText, statusRoot, statusButton, pauseButton, pauseLabel, restartButton);
        SetupPostProcessing();
        CleanupMissingComponents(scene);

        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
    }

    private static void CleanupOldAssets()
    {
        AssetDatabase.DeleteAsset(MeshDir + "/Virion_Nucleocapsid.asset");
        AssetDatabase.DeleteAsset(MatDir + "/Mat_Nucleocapsid.mat");
        AssetDatabase.DeleteAsset(MatDir + "/Mat_Hotspot.mat");
        AssetDatabase.DeleteAsset(MatDir + "/Mat_Floor.mat");
        AssetDatabase.DeleteAsset(MatDir + "/Mat_Spike.mat");
    }

    // ------------------------------------------------------------------ virus model

    private static void BuildVirus(InfoPanel infoPanel,
        Material matEnvelope, Material matEnvelopeXRay, Material matMatrix, Material matMatrixXRay,
        Material matSpike, Material matN, Material matRna, Material matP, Material matL,
        Material matMembrane, Material matCytoplasm, Material matNucleus, Material matReceptor, Material matEndosome, Material matContactGlow,
        HotspotData dEnvelope, HotspotData dSpike, HotspotData dMatrix, HotspotData dCapsid,
        HotspotData dRna, HotspotData dProteinP, HotspotData dProteinL)
    {
        GameObject virusRootGO = FindObj("Virus_Root");
        if (virusRootGO == null)
        {
            virusRootGO = new GameObject("Virus_Root");
            virusRootGO.transform.position = new Vector3(46.142f, -8.796f, 35.379f);
        }
        Transform virusRoot = virusRootGO.transform;
        virusRoot.localScale = Vector3.one * 1.3f;

        for (int i = virusRoot.childCount - 1; i >= 0; i--)
            UnityEngine.Object.DestroyImmediate(virusRoot.GetChild(i).gameObject);

        Transform virion = new GameObject("Virion").transform;
        virion.SetParent(virusRoot, false);

        // ---- meshes (lightweight, ~30k triangles for the whole scene)
        Mesh envMesh = SaveMesh(BuildBulletMesh(EnvelopeLength, EnvelopeRadius, 40, 10, 14, 0.007f), MeshDir + "/Virion_Envelope.asset");
        Mesh matrixMesh = SaveMesh(BuildBulletMesh(0.166f, 0.0338f, 36, 8, 12, 0.006f), MeshDir + "/Virion_Matrix.asset");
        Mesh rnaMesh = SaveMesh(BuildHelixMesh(-0.068f, 0.096f, 0.0315f, 0.0013f, 11f, 200, 5), MeshDir + "/Virion_RNA.asset");
        Mesh nMesh = SaveMesh(BuildNBeadsMesh(-0.068f, 0.096f, 0.0260f, 11f, 96, 0.0072f), MeshDir + "/Virion_NProtein.asset");

        Mesh pMesh = SaveMesh(BuildBlobsMesh(new[]
        {
            new Vector4(-0.058f, 0.004f, 0.006f, 0.0045f),
            new Vector4(-0.050f, 0.008f, 0.004f, 0.0042f),
            new Vector4(-0.042f, 0.011f, 0.001f, 0.0039f),
            new Vector4(-0.034f, 0.012f, -0.002f, 0.0037f),
            new Vector4(-0.026f, 0.011f, -0.005f, 0.0034f)
        }), MeshDir + "/Virion_ProteinP.asset");

        Mesh lMesh = SaveMesh(BuildBlobsMesh(new[]
        {
            new Vector4(0.020f, -0.004f, 0.003f, 0.0095f),
            new Vector4(0.032f, 0.002f, 0.000f, 0.0075f),
            new Vector4(0.014f, -0.012f, -0.002f, 0.0065f)
        }), MeshDir + "/Virion_ProteinL.asset");

        GameObject envelopeGO = CreateMeshObject("Envelope", virion, envMesh, matEnvelope);
        GameObject matrixGO = CreateMeshObject("Matrix_M", virion, matrixMesh, matMatrix);

        Transform capsidGroup = new GameObject("CapsidGroup").transform;
        capsidGroup.SetParent(virion, false);

        GameObject rnaGO = CreateMeshObject("RNA", capsidGroup, rnaMesh, matRna);
        GameObject nGO = CreateMeshObject("Protein_N", capsidGroup, nMesh, matN);
        GameObject pGO = CreateMeshObject("Protein_P", capsidGroup, pMesh, matP);
        GameObject lGO = CreateMeshObject("Protein_L", capsidGroup, lMesh, matL);

        // ---- spikes: ~245 trimeric G spikes, flat end stays bare
        var surfaces = new List<Vector3>();
        var normals = new List<Vector3>();
        int cylCount = 170;
        for (int i = 0; i < cylCount; i++)
        {
            float u = (i + 0.5f) / cylCount;
            float x = Mathf.Lerp(-0.086f, 0.046f, u);
            float ang = i * 137.508f * Mathf.Deg2Rad;
            float cy = Mathf.Cos(ang), cz = Mathf.Sin(ang);
            surfaces.Add(new Vector3(x, EnvelopeRadius * cy, EnvelopeRadius * cz));
            normals.Add(new Vector3(0f, cy, cz));
        }
        float capCenterX = EnvelopeLength * 0.5f - EnvelopeRadius;
        float[] ringAngles = { 16f, 28f, 40f, 52f, 63f, 73f, 81f };
        int[] ringCounts = { 16, 15, 13, 11, 8, 7, 5 };
        for (int r = 0; r < ringAngles.Length; r++)
        {
            float phi = ringAngles[r] * Mathf.Deg2Rad;
            float offset = r * 0.5f;
            for (int j = 0; j < ringCounts[r]; j++)
            {
                float ang = (j + offset) * Mathf.PI * 2f / ringCounts[r];
                float ca = Mathf.Cos(ang), sa = Mathf.Sin(ang);
                normals.Add(new Vector3(Mathf.Sin(phi), Mathf.Cos(phi) * ca, Mathf.Cos(phi) * sa));
                surfaces.Add(new Vector3(capCenterX + EnvelopeRadius * Mathf.Sin(phi), EnvelopeRadius * Mathf.Cos(phi) * ca, EnvelopeRadius * Mathf.Cos(phi) * sa));
            }
        }
        Mesh spikesMesh = SaveMesh(BuildSpikesMesh(surfaces, normals), MeshDir + "/Virion_SpikesG.asset");
        GameObject spikesGO = CreateMeshObject("Spikes_G", virion, spikesMesh, matSpike);

        // ---- colliders + part info
        AddMeshCollider(envelopeGO, envMesh);
        AddMeshCollider(matrixGO, matrixMesh);
        AddMeshCollider(rnaGO, rnaMesh);
        AddMeshCollider(nGO, nMesh);
        AddMeshCollider(pGO, pMesh);
        AddMeshCollider(lGO, lMesh);
        AddMeshCollider(spikesGO, spikesMesh);

        AddPartInfo(envelopeGO, dEnvelope, true);
        AddPartInfo(matrixGO, dMatrix, true);
        AddPartInfo(rnaGO, dRna, false);
        AddPartInfo(nGO, dCapsid, false);
        AddPartInfo(pGO, dProteinP, false);
        AddPartInfo(lGO, dProteinL, false);
        AddPartInfo(spikesGO, dSpike, false);

        // ---- real translucent neuron cell (sphere, dense near the contact pole), receptors and endosome
        Transform membrane = new GameObject("NeuronMembrane").transform;
        membrane.SetParent(virusRoot, false);
        membrane.localPosition = new Vector3(-0.262f, 0f, 0f);

        const float cellRadius = 0.24f;
        Mesh cellMesh = SaveMesh(BuildCellMesh(cellRadius, 36), MeshDir + "/Virion_Membrane.asset");
        GameObject membraneGO = CreateMeshObject("Membrane", membrane, cellMesh, matMembrane);

        Mesh lowSphere = SaveMesh(BuildLowSphereMesh(8, 12), MeshDir + "/Virion_LowSphere.asset");
        GameObject cytoGO = CreateMeshObject("Cytoplasm", membrane, lowSphere, matCytoplasm);
        cytoGO.transform.localPosition = new Vector3(-cellRadius, 0f, 0f);
        cytoGO.transform.localScale = Vector3.one * (cellRadius - 0.015f);

        GameObject nucleusGO = CreateMeshObject("Nucleus", membrane, lowSphere, matNucleus);
        nucleusGO.transform.localPosition = new Vector3(-cellRadius - 0.06f, 0.015f, 0f);
        nucleusGO.transform.localScale = Vector3.one * 0.085f;

        GameObject endosomeGO = CreateMeshObject("Endosome", membrane, lowSphere, matEndosome);
        endosomeGO.transform.localPosition = new Vector3(-0.03f, 0f, 0f);
        endosomeGO.transform.localScale = new Vector3(0.105f, 0.0775f, 0.0775f);
        endosomeGO.SetActive(false);

        Mesh receptorMesh = SaveMesh(BuildReceptorMesh(), MeshDir + "/Virion_Receptor.asset");
        Mesh glowMesh = SaveMesh(BuildLowSphereMesh(4, 6), MeshDir + "/Virion_Glow.asset");

        float[] recAngles = { 90f, 45f, 0f, -45f, -90f };
        var receptors = new List<CellReceptor>();
        var glows = new List<Transform>();
        for (int i = 0; i < recAngles.Length; i++)
        {
            float a = recAngles[i] * Mathf.Deg2Rad;
            float ry = 0.026f * Mathf.Cos(a);
            float rz = -0.026f * Mathf.Sin(a);
            GameObject recGO = CreateMeshObject("Receptor_" + (i + 1), membrane, receptorMesh, matReceptor);
            recGO.transform.localPosition = new Vector3(0.006f, ry, rz);
            var rec = recGO.AddComponent<CellReceptor>();
            rec.receptorRenderer = recGO.GetComponent<Renderer>();
            rec.freeColor = new Color(0.2f, 0.85f, 0.65f, 1f);
            rec.occupiedColor = new Color(1f, 0.45f, 0.15f, 1f);
            receptors.Add(rec);

            GameObject glowGO = CreateMeshObject("ContactGlow_" + (i + 1), membrane, glowMesh, matContactGlow);
            glowGO.transform.localPosition = new Vector3(0.027f, ry, rz);
            glowGO.transform.localScale = Vector3.one * 0.012f;
            glowGO.SetActive(false);
            glows.Add(glowGO.transform);
        }
        membrane.gameObject.SetActive(false);

        // ---- components on Virus_Root
        ShaderController sc = virusRootGO.GetComponent<ShaderController>();
        if (sc == null) sc = virusRootGO.AddComponent<ShaderController>();
        sc.shellRenderers = new[]
        {
            new ShaderController.ShellPair { renderer = envelopeGO.GetComponent<Renderer>(), opaque = matEnvelope, xray = matEnvelopeXRay },
            new ShaderController.ShellPair { renderer = matrixGO.GetComponent<Renderer>(), opaque = matMatrix, xray = matMatrixXRay }
        };
        sc.sectionRenderers = new[]
        {
            envelopeGO.GetComponent<Renderer>(), matrixGO.GetComponent<Renderer>(), rnaGO.GetComponent<Renderer>(),
            nGO.GetComponent<Renderer>(), pGO.GetComponent<Renderer>(), lGO.GetComponent<Renderer>(), spikesGO.GetComponent<Renderer>()
        };
        sc.sectionStart = -0.12f;
        sc.sectionEnd = 0f;
        EditorUtility.SetDirty(sc);

        VirionExploder exploder = virusRootGO.GetComponent<VirionExploder>();
        if (exploder == null) exploder = virusRootGO.AddComponent<VirionExploder>();
        exploder.parts = new[]
        {
            // Compact non-overlapping explosion: all parts stay close to the blue envelope,
            // and the red L protein (polymerase) is pulled in toward the capsid group.
            new VirionExploder.Part { target = envelopeGO.transform, offset = new Vector3(0f, 0.14f, 0f), scale = 1f },
            new VirionExploder.Part { target = matrixGO.transform, offset = new Vector3(0.13f, -0.01f, 0f), scale = 1f },
            new VirionExploder.Part { target = capsidGroup, offset = new Vector3(0f, -0.14f, 0f), scale = 1f },
            new VirionExploder.Part { target = spikesGO.transform, offset = new Vector3(-0.065f, 0.035f, 0f), scale = 1f },
            new VirionExploder.Part { target = nGO.transform, offset = new Vector3(0f, 0.075f, 0f), scale = 1f },
            new VirionExploder.Part { target = rnaGO.transform, offset = new Vector3(0f, 0f, 0f), scale = 1f },
            new VirionExploder.Part { target = pGO.transform, offset = new Vector3(-0.06f, -0.04f, 0.045f), scale = 1f },
            new VirionExploder.Part { target = lGO.transform, offset = new Vector3(0.05f, -0.035f, 0.025f), scale = 1f }
        };
        exploder.duration = 0.7f;
        EditorUtility.SetDirty(exploder);

        AdsorptionMode adsorption = virusRootGO.GetComponent<AdsorptionMode>();
        if (adsorption == null) adsorption = virusRootGO.AddComponent<AdsorptionMode>();
        adsorption.virion = virion;
        adsorption.membraneRoot = membrane;
        adsorption.membraneMeshFilter = membraneGO.GetComponent<MeshFilter>();
        adsorption.endosome = endosomeGO.transform;
        adsorption.spikesRenderer = spikesGO.GetComponent<Renderer>();
        adsorption.contactGlows = glows.ToArray();
        adsorption.capsidGroup = capsidGroup;
        adsorption.receptors = receptors.ToArray();
        adsorption.view = sc;
        adsorption.stageClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sounds/AdsorbTuck.mp3");
        adsorption.virionNeutralPosition = new Vector3(0f, 0f, 0f);
        adsorption.virionStartPosition = new Vector3(0.15f, 0f, 0f);
        adsorption.virionContactPosition = new Vector3(-0.15f, 0f, 0f);
        adsorption.virionEngulfedPosition = new Vector3(-0.175f, 0f, 0f);
        adsorption.capsidExitOffset = new Vector3(-0.30f, 0f, 0f);
        adsorption.dimpleRadius = 0.075f;
        adsorption.dimpleDepth = 0.09f;
        adsorption.dimpleGateMinX = -0.18f;
        adsorption.focusOffset = new Vector3(-0.22f, 0f, 0f);
        adsorption.focusExtraDistance = 0.16f;
        adsorption.approachDuration = 2.2f;
        adsorption.receptorBindDelay = 0.35f;
        adsorption.engulfDuration = 1.7f;
        adsorption.acidDuration = 0.9f;
        adsorption.releaseDuration = 2.2f;
        adsorption.stagePause = 0.7f;
        EditorUtility.SetDirty(adsorption);

        PartInteractor interactor = virusRootGO.GetComponent<PartInteractor>();
        if (interactor == null) interactor = virusRootGO.AddComponent<PartInteractor>();
        interactor.infoPanel = infoPanel;
        interactor.view = sc;
        interactor.adsorption = adsorption;
        interactor.cam = UnityEngine.Object.FindFirstObjectByType<Camera>(FindObjectsInactive.Include);
        interactor.maxClickDistance = 3f;
        interactor.hoverEmission = new Color(0.24f, 0.56f, 0.64f, 1f);
        EditorUtility.SetDirty(interactor);
    }

    private static void AddMeshCollider(GameObject go, Mesh mesh)
    {
        MeshCollider mc = go.AddComponent<MeshCollider>();
        mc.sharedMesh = mesh;
    }

    private static void AddPartInfo(GameObject go, HotspotData data, bool transparentInXRay)
    {
        PartInfo info = go.AddComponent<PartInfo>();
        info.data = data;
        info.transparentInXRay = transparentInXRay;
        info.renderers = new[] { go.GetComponent<Renderer>() };
    }

    // ------------------------------------------------------------------ UI

    private static void SetupUI(TMP_FontAsset font,
        out Toggle tInspect, out Toggle tXRay, out Toggle tSection, out Toggle tExplode, out Toggle tAdsorption,
        out TextMeshProUGUI statusText, out GameObject statusRoot, out Button statusButton, out Button pauseButton, out TextMeshProUGUI pauseLabel, out Button restartButton)
    {
        GameObject canvasGO = FindObj("Canvas");
        if (canvasGO == null) throw new Exception("Canvas not found");
        Transform canvasT = canvasGO.transform;

        RectTransform canvasRT = canvasGO.GetComponent<RectTransform>();
        canvasRT.localScale = Vector3.one;

        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        if (scaler == null) scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        Sprite panelSprite = EnsureRoundedSprite("ui_panel", 64, 16f, 24);
        Sprite smSprite = EnsureRoundedSprite("ui_round_sm", 32, 8f, 10);

        Sprite iconInspect = EnsureIconSprite("icon_inspect", SdInspectIcon);
        Sprite iconXray = EnsureIconSprite("icon_xray", SdXrayIcon);
        Sprite iconSection = EnsureIconSprite("icon_section", SdSectionIcon);
        Sprite iconAdsorption = EnsureIconSprite("icon_adsorption", SdAdsorptionIcon);
        Sprite iconExplode = EnsureIconSprite("icon_explode", SdExplodeIcon);
        Sprite iconVirus = EnsureIconSprite("icon_virus", SdVirusIcon);
        Sprite iconMolecule = EnsureIconSprite("icon_molecule", SdMoleculeIcon);
        Sprite iconRestart = EnsureIconSprite("icon_restart", SdRestartIcon);
        Sprite iconPause = EnsureIconSprite("icon_pause", SdPauseIcon);
        Sprite iconPlay = EnsureIconSprite("icon_play", SdPlayIcon);
        Sprite iconInfo = EnsureIconSprite("icon_info", SdInfoIcon);

        DestroyAllByName("ToolsPanel");
        DestroyAllByName("ModeDock");
        DestroyAllByName("TitleCard");
        DestroyAllByName("ControlsHint_Txt");
        DestroyAllByName("ControlsHint_Panel");
        DestroyAllByName("StatusBar");
        DestroyAllByName("IntroHint_Txt");
        DestroyAllByName("FadeOverlay");

        // ================= Title card =================
        GameObject card = new GameObject("TitleCard", typeof(RectTransform));
        card.transform.SetParent(canvasT, false);
        Place(card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -24f), new Vector2(480f, 98f));
        StyleImage(card, panelSprite, PanelColor, true, false);

        Image virusIcon = NewImage(card.transform, "VirusIcon", iconVirus, AccentColor, false, false);
        virusIcon.preserveAspect = true;
        Place(virusIcon, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(20f, 0f), new Vector2(50f, 50f));

        TextMeshProUGUI cardTitle = NewTmp(card.transform, "TitleCard_Title", "Вирус бешенства", font, 27f, Color.white, TextAlignmentOptions.Left);
        cardTitle.fontStyle = FontStyles.Bold;
        Place(cardTitle, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(84f, -16f), new Vector2(330f, 36f));

        TextMeshProUGUI cardSub = NewTmp(card.transform, "TitleCard_Sub", "Lyssavirus rabies · интерактивная 3D-модель", font, 15f, new Color(0.62f, 0.86f, 0.78f, 1f), TextAlignmentOptions.Left);
        Place(cardSub, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(84f, -54f), new Vector2(340f, 24f));

        Image moleculeIcon = NewImage(card.transform, "MoleculeIcon", iconMolecule, new Color(0.42f, 0.95f, 0.68f, 0.22f), false, false);
        moleculeIcon.preserveAspect = true;
        Place(moleculeIcon, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-14f, 0f), new Vector2(62f, 62f));

        // ================= Controls hint (top-right) =================
        GameObject controlsPanel = new GameObject("ControlsHint_Panel", typeof(RectTransform));
        controlsPanel.transform.SetParent(canvasT, false);
        Place(controlsPanel, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-22f, -20f), new Vector2(900f, 140f));
        StyleImage(controlsPanel, panelSprite, new Color(0.018f, 0.048f, 0.046f, 0.9f), true, false);

        TextMeshProUGUI controlsHint = NewTmp(controlsPanel.transform, "ControlsHint_Txt", "ЛКМ — вращать · колесо — масштаб\nНажмите на часть вируса — узнаете, что это\n1–5 — режимы · R — сброс · F — полный экран", font, 22f, new Color(0.95f, 0.99f, 0.97f, 1f), TextAlignmentOptions.TopRight);
        controlsHint.lineSpacing = 6f;
        Place(controlsHint, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-32f, -22f));

        // ================= Mode dock (bottom) =================
        GameObject dock = new GameObject("ModeDock", typeof(RectTransform));
        dock.transform.SetParent(canvasT, false);
        Place(dock, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 24f), new Vector2(1280f, 110f));
        StyleImage(dock, panelSprite, PanelColor, true, true);

        tInspect = CreateModeButton(dock.transform, 0, "Btn_Inspect", "Осмотр", iconInspect, smSprite, font);
        tXRay = CreateModeButton(dock.transform, 1, "Btn_XRay", "Рентген", iconXray, smSprite, font);
        tSection = CreateModeButton(dock.transform, 2, "Btn_Section", "Сечение", iconSection, smSprite, font);
        tAdsorption = CreateModeButton(dock.transform, 3, "Btn_Adsorption", "Адсорбция", iconAdsorption, smSprite, font);
        tExplode = CreateModeButton(dock.transform, 4, "Btn_Explode", "Разлёт", iconExplode, smSprite, font);

        // ================= Status bar =================
        GameObject statusGO = new GameObject("StatusBar", typeof(RectTransform));
        statusGO.transform.SetParent(canvasT, false);
        statusRoot = statusGO;
        Image statusBg = statusGO.AddComponent<Image>();
        statusBg.sprite = panelSprite;
        statusBg.color = StatusBgColor;
        statusBg.type = Image.Type.Sliced;
        statusBg.raycastTarget = true;
        Place(statusGO, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 140f), new Vector2(1480f, 136f));

        statusButton = statusGO.AddComponent<Button>();
        statusButton.targetGraphic = statusBg;
        statusButton.transition = Selectable.Transition.None;
        statusButton.navigation = new Navigation { mode = Navigation.Mode.None };

        GameObject dotsGO = new GameObject("StepDots", typeof(RectTransform));
        dotsGO.transform.SetParent(statusGO.transform, false);
        Place(dotsGO, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -12f), new Vector2(160f, 14f));
        var dots = new List<Image>();
        for (int i = 0; i < 6; i++)
        {
            Image dot = NewImage(dotsGO.transform, "Dot_" + i, smSprite, DotIdleColor, true, false);
            Place(dot, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2((i - 2.5f) * 22f, 0f), new Vector2(12f, 12f));
            dots.Add(dot);
        }

        statusText = NewTmp(statusGO.transform, "Status_Txt", "", font, 24f, Color.white, TextAlignmentOptions.Center);
        RectTransform statusTextRT = statusText.rectTransform;
        statusTextRT.anchorMin = Vector2.zero;
        statusTextRT.anchorMax = Vector2.one;
        statusTextRT.offsetMin = new Vector2(36f, 40f);
        statusTextRT.offsetMax = new Vector2(-36f, -26f);

        DestroyAllByName("StatusHint_Txt");
        TextMeshProUGUI statusHint = NewTmp(statusGO.transform, "StatusHint_Txt", "Нажмите на описание, чтобы узнать подробнее об этапе", font, 17f, TextMutedColor, TextAlignmentOptions.Center);
        Place(statusHint, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 14f), new Vector2(1000f, 22f));

        // ================= Adsorption playback controls (same look as mode buttons) =================
        DestroyAllByName("PlaybackControls");
        GameObject playGO = new GameObject("PlaybackControls", typeof(RectTransform));
        playGO.transform.SetParent(canvasT, false);
        Place(playGO, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 286f), new Vector2(660f, 102f));

        restartButton = CreateModeLikeButton(playGO.transform, "Restart_Btn", "Заново", iconRestart, smSprite, font, new Vector2(0f, 0.5f), new Vector2(24f, 0f), 252f, 78f);
        pauseButton = CreateModeLikeButton(playGO.transform, "Pause_Btn", "Пауза", iconPause, smSprite, font, new Vector2(0f, 0.5f), new Vector2(296f, 0f), 252f, 78f);

        pauseLabel = pauseButton.GetComponentInChildren<TextMeshProUGUI>();

        DestroyAllByName("PlaybackHint_Txt");
        TextMeshProUGUI playbackHint = NewTmp(playGO.transform, "PlaybackHint_Txt", "Пробел", font, 18f, TextMutedColor, TextAlignmentOptions.Center);
        Place(playbackHint, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(562f, 0f), new Vector2(84f, 50f));

        playGO.SetActive(false);

        statusGO.SetActive(false);

        // ================= Info panel =================
        DestroyAllByName("InfoPanel_Window");
        GameObject window = new GameObject("InfoPanel_Window", typeof(RectTransform));
        window.transform.SetParent(canvasT, false);
        Place(window, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 54f), new Vector2(1320f, 690f));
        StyleImage(window, panelSprite, new Color(0.014f, 0.044f, 0.041f, 0.96f), true, true);
        Outline windowOutline = window.AddComponent<Outline>();
        windowOutline.effectColor = new Color(0.36f, 0.84f, 0.70f, 0.42f);
        windowOutline.effectDistance = new Vector2(1.5f, -1.5f);
        CanvasGroup infoGroup = window.AddComponent<CanvasGroup>();
        infoGroup.alpha = 0f;
        infoGroup.blocksRaycasts = true;

        Image watermark = NewImage(window.transform, "InfoWatermark", iconVirus, new Color(0.42f, 0.95f, 0.68f, 0.10f), false, false);
        watermark.preserveAspect = true;
        Place(watermark, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-34f, -24f), new Vector2(280f, 280f));

        Image accentBar = NewImage(window.transform, "AccentBar", smSprite, AccentColor, true, false);
        Place(accentBar, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(50f, -38f), new Vector2(4f, 24f));

        TextMeshProUGUI kicker = NewTmp(window.transform, "InfoKicker_Txt", "ЧАСТЬ ВИРУСА", font, 16f, AccentColor, TextAlignmentOptions.Left);
        kicker.characterSpacing = 8f;
        kicker.fontStyle = FontStyles.Bold;
        Place(kicker, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(66f, -34f), new Vector2(820f, 26f));

        TextMeshProUGUI title = NewTmp(window.transform, "Title_Txt", "Заголовок", font, 42f, Color.white, TextAlignmentOptions.TopLeft);
        title.fontStyle = FontStyles.Bold;
        title.lineSpacing = 2f;
        title.enableAutoSizing = false;
        Place(title, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(50f, -66f), new Vector2(900f, 116f));

        TextMeshProUGUI s1Title;
        TextMeshProUGUI s1Text;
        CreateInfoCard(window.transform, "InfoCard1", new Vector2(50f, -196f), new Vector2(566f, 332f), font, smSprite, out s1Title, out s1Text);
        TextMeshProUGUI s2Title;
        TextMeshProUGUI s2Text;
        CreateInfoCard(window.transform, "InfoCard2", new Vector2(642f, -196f), new Vector2(566f, 332f), font, smSprite, out s2Title, out s2Text);

        Image infoHintIcon = NewImage(window.transform, "InfoHintIcon", iconInfo, new Color(0.78f, 0.95f, 0.88f, 0.9f), false, false);
        infoHintIcon.preserveAspect = true;
        Place(infoHintIcon, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(52f, 38f), new Vector2(28f, 28f));

        TextMeshProUGUI infoHint = NewTmp(window.transform, "InfoHint_Txt",
            "Нажмите на объект, чтобы изучить его", font, 17f, TextMutedColor, TextAlignmentOptions.MidlineLeft);
        Place(infoHint, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(92f, 36f), new Vector2(760f, 34f));

        GameObject closeGO = new GameObject("Close_Btn", typeof(RectTransform));
        closeGO.transform.SetParent(window.transform, false);
        Place(closeGO, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-50f, 28f), new Vector2(220f, 58f));
        Image closeBg = StyleImage(closeGO, smSprite, AccentColor, true, true);
        Button closeBtn = closeGO.AddComponent<Button>();
        closeBtn.targetGraphic = closeBg;
        closeBtn.transition = Selectable.Transition.ColorTint;
        closeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
        ColorBlock closeColors = closeBtn.colors;
        closeColors.normalColor = Color.white;
        closeColors.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
        closeColors.pressedColor = new Color(0.78f, 0.92f, 0.86f, 1f);
        closeColors.selectedColor = Color.white;
        closeColors.fadeDuration = 0.08f;
        closeBtn.colors = closeColors;
        TextMeshProUGUI closeLabel = NewTmp(closeGO.transform, "Label", "Понятно", font, 22f, new Color(0.015f, 0.10f, 0.075f, 1f), TextAlignmentOptions.Center);
        closeLabel.fontStyle = FontStyles.Bold;
        closeLabel.raycastTarget = false;
        Place(closeLabel, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

        window.SetActive(false);

        InfoPanel infoPanel = canvasGO.GetComponent<InfoPanel>();
        if (infoPanel != null)
        {
            infoPanel.panelRoot = window;
            infoPanel.titleText = title;
            infoPanel.section1Title = s1Title;
            infoPanel.section1Text = s1Text;
            infoPanel.section2Title = s2Title;
            infoPanel.section2Text = s2Text;
            infoPanel.hintText = infoHint;
            infoPanel.closeButton = closeBtn;
            infoPanel.closeLabel = closeLabel;
            infoPanel.accentBar = accentBar;
            infoPanel.kickerText = kicker;
            EditorUtility.SetDirty(infoPanel);
        }

        UIManager ui = canvasGO.GetComponent<UIManager>();
        if (ui != null)
        {
            ui.statusRoot = statusRoot;
            ui.statusText = statusText;
            ui.stepDots = dots.ToArray();
            EditorUtility.SetDirty(ui);
        }
    }

    private static void CreateInfoCard(Transform parent, string name, Vector2 pos, Vector2 size, TMP_FontAsset font, Sprite bgSprite,
        out TextMeshProUGUI heading, out TextMeshProUGUI body)
    {
        GameObject card = new GameObject(name, typeof(RectTransform));
        card.transform.SetParent(parent, false);
        Place(card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), pos, size);
        StyleImage(card, bgSprite, new Color(0.032f, 0.092f, 0.084f, 0.92f), true, false);
        Outline outline = card.AddComponent<Outline>();
        outline.effectColor = new Color(0.34f, 0.80f, 0.66f, 0.32f);
        outline.effectDistance = new Vector2(1.2f, -1.2f);

        heading = NewTmp(card.transform, "Heading", "", font, 22f, AccentColor, TextAlignmentOptions.TopLeft);
        heading.fontStyle = FontStyles.Bold;
        heading.raycastTarget = false;
        Place(heading, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -20f), new Vector2(size.x - 48f, 32f));

        body = NewTmp(card.transform, "Body", "", font, 20f, TextMainColor, TextAlignmentOptions.TopLeft);
        body.lineSpacing = 8f;
        body.enableAutoSizing = false;
        body.raycastTarget = false;
        Place(body, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -62f), new Vector2(size.x - 48f, size.y - 86f));
    }

    private static float SdInspectIcon(float x, float y)
    {
        float d = SdRing(x, y, 64f, 64f, 32f, 4.2f);
        d = Mathf.Min(d, SdCircle(x, y, 64f, 64f, 8f));
        d = Mathf.Min(d, SdSegment(x, y, 64f, 20f, 64f, 34f, 4f));
        d = Mathf.Min(d, SdSegment(x, y, 64f, 94f, 64f, 108f, 4f));
        d = Mathf.Min(d, SdSegment(x, y, 20f, 64f, 34f, 64f, 4f));
        d = Mathf.Min(d, SdSegment(x, y, 94f, 64f, 108f, 64f, 4f));
        return d;
    }

    private static float SdXrayIcon(float x, float y)
    {
        float d = SdRing(x, y, 64f, 64f, 38f, 4.5f);
        d = Mathf.Min(d, SdRing(x, y, 64f, 64f, 21f, 3.8f));
        d = Mathf.Min(d, SdCircle(x, y, 64f, 64f, 6.5f));
        return d;
    }

    private static float SdSectionIcon(float x, float y)
    {
        float d = SdRing(x, y, 64f, 64f, 40f, 4.5f);
        float leftHalf = Mathf.Max(SdCircle(x, y, 64f, 64f, 31f), x - 63f);
        return Mathf.Min(d, leftHalf);
    }

    private static float SdAdsorptionIcon(float x, float y)
    {
        float d = SdCircle(x, y, 64f, 24f, 9.5f);
        d = Mathf.Min(d, SdCircle(x, y, 64f, 64f, 7.5f));
        d = Mathf.Min(d, SdCircle(x, y, 28f, 100f, 9.5f));
        d = Mathf.Min(d, SdCircle(x, y, 100f, 100f, 9.5f));
        d = Mathf.Min(d, SdSegment(x, y, 64f, 33f, 64f, 57f, 4.2f));
        d = Mathf.Min(d, SdSegment(x, y, 60f, 68f, 34f, 93f, 4.2f));
        d = Mathf.Min(d, SdSegment(x, y, 68f, 68f, 94f, 93f, 4.2f));
        return d;
    }

    private static float SdDiagonalArrow(float x, float y, float sx, float sy)
    {
        float tx = 64f + sx * 36f;
        float ty = 64f + sy * 36f;
        float d = SdSegment(x, y, 64f + sx * 12f, 64f + sy * 12f, tx, ty, 4.2f);
        d = Mathf.Min(d, SdSegment(x, y, tx, ty, 64f + sx * 20f, ty, 4.2f));
        d = Mathf.Min(d, SdSegment(x, y, tx, ty, tx, 64f + sy * 20f, 4.2f));
        return d;
    }

    private static float SdExplodeIcon(float x, float y)
    {
        float a = SdDiagonalArrow(x, y, 1f, 1f);
        a = Mathf.Min(a, SdDiagonalArrow(x, y, 1f, -1f));
        a = Mathf.Min(a, SdDiagonalArrow(x, y, -1f, 1f));
        a = Mathf.Min(a, SdDiagonalArrow(x, y, -1f, -1f));
        return a;
    }

    private static float SdInfoIcon(float x, float y)
    {
        float d = SdRing(x, y, 64f, 64f, 40f, 4.5f);
        d = Mathf.Min(d, SdCircle(x, y, 64f, 42f, 6.5f));
        d = Mathf.Min(d, SdSegment(x, y, 64f, 58f, 64f, 90f, 5f));
        return d;
    }

    private static float SdVirusIcon(float x, float y)
    {
        float d = SdCircle(x, y, 64f, 64f, 22f);
        for (int k = 0; k < 8; k++)
        {
            float a = k * Mathf.PI / 4f;
            float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
            d = Mathf.Min(d, SdSegment(x, y, 64f + ca * 20f, 64f + sa * 20f, 64f + ca * 28f, 64f + sa * 28f, 2.4f));
            d = Mathf.Min(d, SdCircle(x, y, 64f + ca * 33f, 64f + sa * 33f, 3.8f));
        }
        return d;
    }

    private static float SdHex(float x, float y, float cx, float cy, float r)
    {
        float qx = Mathf.Abs(x - cx), qy = Mathf.Abs(y - cy);
        return Mathf.Max(qx * 0.8660254f + qy * 0.5f, qy) - r;
    }

    private static float SdHexRing(float x, float y, float cx, float cy, float r, float t)
    {
        return Mathf.Abs(SdHex(x, y, cx, cy, r)) - t;
    }

    private static float SdMoleculeIcon(float x, float y)
    {
        float d = SdHexRing(x, y, 64f, 66f, 24f, 3.2f);
        d = Mathf.Min(d, SdHexRing(x, y, 30f, 42f, 13f, 2.8f));
        d = Mathf.Min(d, SdHexRing(x, y, 98f, 44f, 13f, 2.8f));
        d = Mathf.Min(d, SdSegment(x, y, 46f, 53f, 54f, 57f, 2.4f));
        d = Mathf.Min(d, SdSegment(x, y, 82f, 57f, 88f, 54f, 2.4f));
        d = Mathf.Min(d, SdCircle(x, y, 64f, 66f, 5f));
        return d;
    }

    private static float SdEnvelopeIcon(float x, float y)
    {
        // Lipid envelope: ring of lipid heads (bilayer) with a core
        float d = SdRing(x, y, 64f, 64f, 33f, 4.5f);
        for (int k = 0; k < 10; k++)
        {
            float a = k * Mathf.PI * 2f / 10f;
            float c = Mathf.Cos(a), s = Mathf.Sin(a);
            d = Mathf.Min(d, SdCircle(x, y, 64f + c * 44f, 64f + s * 44f, 5.2f));
            d = Mathf.Min(d, SdSegment(x, y, 64f + c * 34f, 64f + s * 34f, 64f + c * 40f, 64f + s * 40f, 2.2f));
        }
        d = Mathf.Min(d, SdCircle(x, y, 64f, 64f, 5.5f));
        return d;
    }

    private static float SdSpikeIcon(float x, float y)
    {
        // Trimeric G glycoprotein: stem with three clubbed heads
        float d = SdSegment(x, y, 64f, 108f, 64f, 74f, 4.8f);
        d = Mathf.Min(d, SdCircle(x, y, 64f, 74f, 6.5f));
        d = Mathf.Min(d, SdSegment(x, y, 64f, 70f, 44f, 52f, 4f));
        d = Mathf.Min(d, SdCircle(x, y, 44f, 44f, 10.5f));
        d = Mathf.Min(d, SdSegment(x, y, 64f, 70f, 64f, 42f, 4f));
        d = Mathf.Min(d, SdCircle(x, y, 64f, 34f, 10.5f));
        d = Mathf.Min(d, SdSegment(x, y, 64f, 70f, 84f, 52f, 4f));
        d = Mathf.Min(d, SdCircle(x, y, 84f, 44f, 10.5f));
        return d;
    }

    private static float SdMatrixIcon(float x, float y)
    {
        // Inner M protein scaffold: lattice inside the shell
        float d = SdRing(x, y, 64f, 64f, 44f, 4.5f);
        d = Mathf.Min(d, SdSegment(x, y, 36f, 46f, 92f, 82f, 3.2f));
        d = Mathf.Min(d, SdSegment(x, y, 36f, 82f, 92f, 46f, 3.2f));
        d = Mathf.Min(d, SdSegment(x, y, 64f, 26f, 64f, 102f, 3.2f));
        d = Mathf.Min(d, SdCircle(x, y, 64f, 64f, 5f));
        return d;
    }

    private static float SdCapsidIcon(float x, float y)
    {
        // Nucleocapsid: N-protein beads coiled around the RNA strand
        float d = SdRing(x, y, 34f, 92f, 13f, 4.6f);
        d = Mathf.Min(d, SdRing(x, y, 54f, 70f, 13f, 4.6f));
        d = Mathf.Min(d, SdRing(x, y, 72f, 50f, 13f, 4.6f));
        d = Mathf.Min(d, SdRing(x, y, 90f, 30f, 11f, 4.2f));
        d = Mathf.Min(d, SdCircle(x, y, 34f, 92f, 4f));
        d = Mathf.Min(d, SdCircle(x, y, 54f, 70f, 4f));
        d = Mathf.Min(d, SdCircle(x, y, 72f, 50f, 4f));
        d = Mathf.Min(d, SdSegment(x, y, 44f, 82f, 62f, 62f, 3f));
        d = Mathf.Min(d, SdSegment(x, y, 62f, 60f, 82f, 40f, 3f));
        return d;
    }

    private static float SdRnaIcon(float x, float y)
    {
        // Single-stranded RNA with nucleotide bases
        float d = SdSegment(x, y, 18f, 88f, 36f, 66f, 4.4f);
        d = Mathf.Min(d, SdSegment(x, y, 36f, 66f, 54f, 84f, 4.4f));
        d = Mathf.Min(d, SdSegment(x, y, 54f, 84f, 72f, 58f, 4.4f));
        d = Mathf.Min(d, SdSegment(x, y, 72f, 58f, 90f, 76f, 4.4f));
        d = Mathf.Min(d, SdSegment(x, y, 90f, 76f, 108f, 52f, 4.4f));
        float[] bx = { 28f, 46f, 64f, 82f, 100f };
        float[] by = { 78f, 74f, 74f, 66f, 66f };
        for (int i = 0; i < bx.Length; i++)
            d = Mathf.Min(d, SdSegment(x, y, bx[i], by[i], bx[i] - 4f, by[i] - 14f, 2.8f));
        return d;
    }

    private static float SdProteinPIcon(float x, float y)
    {
        // Helper protein P attached to the RNA strand
        float d = SdSegment(x, y, 20f, 94f, 42f, 84f, 4f);
        d = Mathf.Min(d, SdSegment(x, y, 42f, 84f, 64f, 94f, 4f));
        d = Mathf.Min(d, SdSegment(x, y, 64f, 94f, 88f, 84f, 4f));
        d = Mathf.Min(d, SdSegment(x, y, 78f, 72f, 78f, 84f, 4.5f));
        d = Mathf.Min(d, SdRing(x, y, 68f, 48f, 12f, 4.6f));
        d = Mathf.Min(d, SdRing(x, y, 90f, 52f, 14f, 4.6f));
        d = Mathf.Min(d, SdCircle(x, y, 79f, 50f, 5f));
        return d;
    }

    private static float SdProteinLIcon(float x, float y)
    {
        // Polymerase L: clamp gripping the RNA and synthesising a copy
        float d = Mathf.Abs(SdCircle(x, y, 58f, 62f, 32f)) - 7f;
        d = Mathf.Max(d, -SdCircle(x, y, 94f, 82f, 18f));
        d = Mathf.Min(d, SdSegment(x, y, 22f, 62f, 92f, 62f, 3.6f));
        d = Mathf.Min(d, SdSegment(x, y, 38f, 80f, 54f, 92f, 3.2f));
        d = Mathf.Min(d, SdCircle(x, y, 108f, 40f, 5f));
        d = Mathf.Min(d, SdCircle(x, y, 114f, 56f, 4f));
        return d;
    }

    private static float SdStageIcon(float x, float y)
    {
        float d = SdRing(x, y, 58f, 66f, 34f, 4.5f);
        d = Mathf.Min(d, SdCircle(x, y, 92f, 66f, 9f));
        d = Mathf.Min(d, SdRing(x, y, 48f, 58f, 9f, 3f));
        return d;
    }

    private static float SdRestartIcon(float x, float y)
    {
        // clockwise circular arrow
        float cx = 64f, cy = 64f, r = 30f;
        float dx = x - cx, dy = y - cy;
        float ang = Mathf.Atan2(dy, dx);
        float d = SdRing(x, y, cx, cy, r, 4.6f);
        // cut a gap in the upper-right quadrant
        bool inGap = ang > -1.15f && ang < 0.05f && Mathf.Abs(dx) + Mathf.Abs(dy) > 8f;
        if (inGap) d = 100f;
        // arrow head at top of the ring, pointing right
        d = Mathf.Min(d, SdSegment(x, y, cx + 2f, cy - r - 10f, cx + 20f, cy - r, 4.2f));
        d = Mathf.Min(d, SdSegment(x, y, cx + 20f, cy - r, cx + 2f, cy - r + 10f, 4.2f));
        return d;
    }

    private static float SdPauseIcon(float x, float y)
    {
        float d = SdSegment(x, y, 48f, 38f, 48f, 90f, 7f);
        d = Mathf.Min(d, SdSegment(x, y, 80f, 38f, 80f, 90f, 7f));
        return d;
    }

    private static float SdPlayIcon(float x, float y)
    {
        float d = SdSegment(x, y, 47f, 36f, 47f, 92f, 4.6f);
        d = Mathf.Min(d, SdSegment(x, y, 47f, 36f, 90f, 64f, 4.6f));
        d = Mathf.Min(d, SdSegment(x, y, 90f, 64f, 47f, 92f, 4.6f));
        return d;
    }

    private static Button CreateModeLikeButton(Transform parent, string goName, string label, Sprite iconSprite, Sprite bgSprite, TMP_FontAsset font, Vector2 anchor, Vector2 pos, float width, float height)
    {
        GameObject go = new GameObject(goName, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        Place(go, anchor, anchor, anchor, pos, new Vector2(width, height));

        Image bg = go.AddComponent<Image>();
        bg.sprite = bgSprite;
        bg.type = Image.Type.Sliced;
        bg.color = ButtonNormalColor;
        bg.raycastTarget = true;

        Button btn = go.AddComponent<Button>();
        btn.targetGraphic = bg;
        btn.transition = Selectable.Transition.ColorTint;
        btn.navigation = new Navigation { mode = Navigation.Mode.None };
        ColorBlock cb = btn.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = new Color(1.25f, 1.45f, 1.38f, 1f);
        cb.pressedColor = new Color(0.78f, 1.05f, 0.98f, 1f);
        cb.selectedColor = Color.white;
        cb.fadeDuration = 0.08f;
        btn.colors = cb;

        if (iconSprite != null)
        {
            GameObject iconGO = new GameObject("Icon", typeof(RectTransform));
            iconGO.transform.SetParent(go.transform, false);
            Image icon = iconGO.AddComponent<Image>();
            icon.sprite = iconSprite;
            icon.color = IconNormalColor;
            icon.preserveAspect = true;
            icon.raycastTarget = false;
            Place(iconGO, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(20f, 0f), new Vector2(38f, 38f));
        }

        TextMeshProUGUI txt = NewTmp(go.transform, "Label", label, font, 25f, LabelNormalColor, TextAlignmentOptions.Left);
        Place(txt, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(70f, 0f), new Vector2(width - 86f, 56f));
        txt.raycastTarget = false;
        txt.enableAutoSizing = false;
        return btn;
    }

    private static Toggle CreateModeButton(Transform dock, int index, string goName, string label, Sprite iconSprite, Sprite bgSprite, TMP_FontAsset font)
    {
        GameObject go = new GameObject(goName, typeof(RectTransform));
        go.transform.SetParent(dock, false);
        Place(go, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(20f + index * 250f, 0f), new Vector2(236f, 78f));

        Image bg = go.AddComponent<Image>();
        bg.sprite = bgSprite;
        bg.type = Image.Type.Sliced;
        bg.color = ButtonNormalColor;
        bg.raycastTarget = true;

        GameObject iconGO = new GameObject("Icon", typeof(RectTransform));
        iconGO.transform.SetParent(go.transform, false);
        Image icon = iconGO.AddComponent<Image>();
        icon.sprite = iconSprite;
        icon.color = IconNormalColor;
        icon.raycastTarget = false;
        icon.preserveAspect = true;
        Place(iconGO, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(18f, 0f), new Vector2(40f, 40f));

        TextMeshProUGUI txt = NewTmp(go.transform, "Label", label, font, 25f, LabelNormalColor, TextAlignmentOptions.Left);
        Place(txt, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(68f, 0f), new Vector2(158f, 56f));

        Toggle toggle = go.AddComponent<Toggle>();
        toggle.targetGraphic = bg;
        toggle.graphic = null;
        toggle.transition = Selectable.Transition.None;
        toggle.SetIsOnWithoutNotify(false);

        ToggleStyle style = go.AddComponent<ToggleStyle>();
        style.toggle = toggle;
        style.background = bg;
        style.icon = icon;
        style.label = txt;
        style.backgroundNormal = ButtonNormalColor;
        style.backgroundActive = ButtonActiveColor;
        style.iconNormal = IconNormalColor;
        style.iconActive = Color.white;
        style.labelNormal = LabelNormalColor;
        style.labelActive = Color.white;

        if (go.GetComponent<ToggleClickSound>() == null) go.AddComponent<ToggleClickSound>();
        return toggle;
    }

    // ------------------------------------------------------------------ managers / camera

    private static void WireManagers(Toggle tInspect, Toggle tXRay, Toggle tSection, Toggle tExplode, Toggle tAdsorption,
        TextMeshProUGUI statusText, GameObject statusRoot, Button statusButton, Button pauseButton, TextMeshProUGUI pauseLabel, Button restartButton)
    {
        GameObject managers = FindObj("_Managers");
        if (managers == null) throw new Exception("_Managers not found");
        GameObjectUtility.RemoveMonoBehavioursWithMissingScript(managers);

        GameManager gm = managers.GetComponent<GameManager>();
        OrbitCamera orbit = UnityEngine.Object.FindFirstObjectByType<OrbitCamera>(FindObjectsInactive.Include);

        if (gm != null)
        {
            gm.playerCamera = orbit;
            gm.toolPanel = FindObj("ModeDock");
            EditorUtility.SetDirty(gm);
        }

        if (orbit != null)
        {
            orbit.target = FindObj("Virus_Root").transform;
            orbit.minDistance = 0.16f;
            orbit.maxDistance = 1.2f;
            orbit.orbitSensitivity = 0.28f;
            orbit.zoomSpeed = 0.22f;
            orbit.smoothTime = 0.06f;
            orbit.defaultDistance = 0.45f;
            orbit.defaultValueDirection = new Vector3(-0.07f, 0.07f, -1f);
            EditorUtility.SetDirty(orbit);
        }

        if (managers.GetComponent<AppBootstrap>() == null) managers.AddComponent<AppBootstrap>();
        AdaptivePerformance perf = managers.GetComponent<AdaptivePerformance>();
        if (perf == null) perf = managers.AddComponent<AdaptivePerformance>();
        EditorUtility.SetDirty(perf);

        GameObject virusRoot = FindObj("Virus_Root");
        LabController lab = managers.GetComponent<LabController>();
        if (lab == null) lab = managers.AddComponent<LabController>();
        lab.view = virusRoot.GetComponent<ShaderController>();
        lab.exploder = virusRoot.GetComponent<VirionExploder>();
        lab.adsorption = virusRoot.GetComponent<AdsorptionMode>();
        lab.toggleInspect = tInspect;
        lab.toggleXRay = tXRay;
        lab.toggleSection = tSection;
        lab.toggleExplode = tExplode;
        lab.toggleAdsorption = tAdsorption;
        lab.sectionCutPosition = 0f;
        lab.sectionAnimationDuration = 0.8f;
        EditorUtility.SetDirty(lab);

        AdsorptionMode adsorption = virusRoot.GetComponent<AdsorptionMode>();
        if (adsorption != null)
        {
            adsorption.ui = FindObj("Canvas").GetComponent<UIManager>();
            adsorption.infoPanel = UnityEngine.Object.FindFirstObjectByType<InfoPanel>(FindObjectsInactive.Include);
            adsorption.stageInfos = new[]
            {
                AssetDatabase.LoadAssetAtPath<HotspotData>(DataDir + "/Data_Stage1.asset"),
                AssetDatabase.LoadAssetAtPath<HotspotData>(DataDir + "/Data_Stage2.asset"),
                AssetDatabase.LoadAssetAtPath<HotspotData>(DataDir + "/Data_Stage3.asset"),
                AssetDatabase.LoadAssetAtPath<HotspotData>(DataDir + "/Data_Stage4.asset"),
                AssetDatabase.LoadAssetAtPath<HotspotData>(DataDir + "/Data_Stage5.asset"),
                AssetDatabase.LoadAssetAtPath<HotspotData>(DataDir + "/Data_Stage6.asset")
            };
            adsorption.pauseButton = pauseButton;
            adsorption.pauseLabel = pauseLabel;
            Transform pauseIconT = pauseButton != null ? pauseButton.transform.Find("Icon") : null;
            adsorption.pauseIcon = pauseIconT != null ? pauseIconT.GetComponent<Image>() : null;
            adsorption.pauseSprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteDir + "/icon_pause.png");
            adsorption.resumeSprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteDir + "/icon_play.png");
            adsorption.stepButton = statusButton;
            adsorption.restartButton = restartButton;
            adsorption.orbit = orbit;
            EditorUtility.SetDirty(adsorption);
        }

        PartInteractor interactor = virusRoot.GetComponent<PartInteractor>();
        if (interactor != null)
        {
            interactor.cam = UnityEngine.Object.FindFirstObjectByType<Camera>(FindObjectsInactive.Include);
            EditorUtility.SetDirty(interactor);
        }
    }

    // ------------------------------------------------------------------ environment / post-processing / pipeline

    private static void BuildEnvironment()
    {
        // Lab room built from the lightest ready-made room of the sci-fi kit:
        // 22.8 x 22.8 x 5.25 m, ~5.4k triangles, ~10 URP/Lit materials with 1024 textures.
        GameObject level = FindObj("_Level");
        if (level != null)
            for (int i = level.transform.childCount - 1; i >= 0; i--)
                UnityEngine.Object.DestroyImmediate(level.transform.GetChild(i).gameObject);
        if (level == null) level = new GameObject("_Level");
        GameObject oldRoom = FindObj("LabRoom");
        if (oldRoom != null) UnityEngine.Object.DestroyImmediate(oldRoom);
        GameObject oldFloor = FindObj("LabFloor");
        if (oldFloor != null) UnityEngine.Object.DestroyImmediate(oldFloor);
        GameObject refProbe = FindObj("Reflection Probe 1");
        if (refProbe != null) UnityEngine.Object.DestroyImmediate(refProbe);

        GameObject virusRoot = FindObj("Virus_Root");
        if (virusRoot != null) virusRoot.transform.position = new Vector3(46.142f, -8.796f, 35.379f);
        Vector3 v = virusRoot != null ? virusRoot.transform.position : new Vector3(46.142f, -8.796f, 35.379f);

        // --- compact lab room around the desk ---
        const string roomPath = "Assets/LabEnvironment/3D Scifi Kit Starter Kit_HD/Your_Hown_Prefabs/Simple_Room_01.prefab";
        GameObject roomPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(roomPath);
        if (roomPrefab != null)
        {
            GameObject room = (GameObject)PrefabUtility.InstantiatePrefab(roomPrefab, level.transform);
            PrefabUtility.UnpackPrefabInstance(room, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            room.name = "LabRoom";
            room.transform.SetParent(level.transform, false);
            // prefab interior spans x/z 0..18 (walls up to 20), floor plane at y = 0, ceiling at y = 4.5
            room.transform.localPosition = new Vector3(v.x - 9f, -10f, v.z - 9f);
            room.transform.localRotation = Quaternion.identity;

            // the kit prefab brings 74 tiny Light components — they are useless for WebGL and
            // would blow the per-object light budget, so the room is lit by our own rig instead
            foreach (Light l in room.GetComponentsInChildren<Light>(true))
                UnityEngine.Object.DestroyImmediate(l);

            int roomRend = 0;
            long roomTris = 0;
            foreach (MeshRenderer mr in room.GetComponentsInChildren<MeshRenderer>(true))
            {
                MeshFilter mf = mr.GetComponent<MeshFilter>();
                if (mf == null || mf.sharedMesh == null) continue;
                roomRend++;
                roomTris += mf.sharedMesh.triangles.Length / 3;
            }
            // close the four wall portals with the kit's vertical doors (no black openings in the room)
            const string doorPath = "Assets/LabEnvironment/3D Scifi Kit Starter Kit_HD/Prefabs/Doors/Door_Vert_01.prefab";
            GameObject doorPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(doorPath);
            if (doorPrefab != null)
            {
                Vector3[] doorPos =
                {
                    new Vector3(6.0f, 0f, 17.62f),
                    new Vector3(12.0f, 0f, 0.38f),
                    new Vector3(20.38f, 0f, 6.0f),
                    new Vector3(-2.38f, 0f, 12.0f)
                };
                Vector3[] doorEuler =
                {
                    new Vector3(0f, 90f, 0f),
                    new Vector3(0f, -90f, 0f),
                    new Vector3(0f, 0f, 0f),
                    new Vector3(0f, 180f, 0f)
                };
                for (int di = 0; di < doorPos.Length; di++)
                {
                    GameObject door = (GameObject)PrefabUtility.InstantiatePrefab(doorPrefab, room.transform);
                    PrefabUtility.UnpackPrefabInstance(door, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
                    door.name = "LabDoor_" + (di + 1);
                    door.transform.SetParent(room.transform, false);
                    door.transform.localPosition = doorPos[di];
                    door.transform.localRotation = Quaternion.Euler(doorEuler[di]);
                    foreach (Light dl in door.GetComponentsInChildren<Light>(true))
                        UnityEngine.Object.DestroyImmediate(dl);
                }
            }

            Debug.Log("VirusLabBuilder: room renderers=" + roomRend + " tris=" + roomTris);
        }
        else
        {
            Debug.LogWarning("VirusLabBuilder: Simple_Room_01 prefab not found");
        }

        // Bring the doctor back at his desk: the prefab is authored at ~0.33 units tall,
        // the original scene scaled it by 5 — use 4.6 so he is a full-size character, not a speck.
        GameObject doctor = GameObject.Find("Lowpoly_Doctor");
        if (doctor != null)
        {
            doctor.transform.position = new Vector3(47.0f, -10f, 36.35f);
            doctor.transform.localScale = Vector3.one * 4.6f;
            foreach (Renderer r in doctor.GetComponentsInChildren<Renderer>(true))
                r.enabled = true;
        }

        // Soft gradient backdrop (still visible through the room windows / openings).
        GameObject oldBackdrop = FindObj("VirusBackdrop"); if (oldBackdrop != null) UnityEngine.Object.DestroyImmediate(oldBackdrop);
        Mesh bdMesh = SaveMesh(BuildLowSphereMesh(10, 16), MeshDir + "/Virion_Backdrop.asset");
        GameObject backdrop = CreateMeshObject("VirusBackdrop", null, bdMesh, EnsureBackdropMaterial());
        backdrop.transform.position = v;
        backdrop.transform.localScale = Vector3.one * 12f;

        // --- lighting rig (recreated every run so tuning always applies) ---
        string[] oldLightNames = { "KeyLight", "LabLamp", "RimLight", "FillLight", "RoomLight" };
        foreach (string ln in oldLightNames)
        {
            GameObject old = FindObj(ln);
            if (old != null) UnityEngine.Object.DestroyImmediate(old);
        }

        // key light: warm back-top rim that sculpts the virus
        GameObject key = new GameObject("KeyLight");
        Light ld = key.AddComponent<Light>();
        ld.type = LightType.Directional;
        ld.intensity = 1.15f;
        ld.color = new Color(1.0f, 0.97f, 0.90f, 1f);
        ld.shadows = LightShadows.Soft;
        ld.shadowStrength = 0.75f;
        key.transform.rotation = Quaternion.Euler(46f, -128f, 0f);

        // fill light aimed toward +Z so it actually lights the camera-facing wall, desk and doctor
        GameObject fill = new GameObject("FillLight");
        Light lf = fill.AddComponent<Light>();
        lf.type = LightType.Directional;
        lf.intensity = 0.75f;
        lf.color = new Color(0.78f, 0.88f, 1.0f, 1f);
        lf.shadows = LightShadows.None;
        fill.transform.rotation = Quaternion.Euler(18f, -25f, 0f);

        // large soft ceiling light that brightens the whole room
        GameObject roomLight = new GameObject("RoomLight");
        Light lr = roomLight.AddComponent<Light>();
        lr.type = LightType.Point;
        lr.intensity = 3.2f;
        lr.range = 18f;
        lr.color = new Color(1f, 0.94f, 0.86f, 1f);
        lr.shadows = LightShadows.None;
        roomLight.transform.position = new Vector3(v.x, -6.4f, v.z + 0.4f);

        // warm desk lamp above the instruments (kept gentle: the desk surface glows enough by itself)
        GameObject lamp = new GameObject("LabLamp");
        Light l2 = lamp.AddComponent<Light>();
        l2.type = LightType.Point;
        l2.intensity = 0.35f;
        l2.range = 4f;
        l2.color = new Color(1f, 0.93f, 0.85f, 1f);
        l2.shadows = LightShadows.None;
        lamp.transform.position = new Vector3(v.x + 0.45f, v.y + 0.85f, v.z + 0.55f);

        // cool rim from behind the model
        GameObject rim = new GameObject("RimLight");
        Light l3 = rim.AddComponent<Light>();
        l3.type = LightType.Point;
        l3.intensity = 1.15f;
        l3.range = 1.9f;
        l3.color = new Color(0.35f, 0.65f, 1f, 1f);
        l3.shadows = LightShadows.None;
        rim.transform.position = new Vector3(v.x - 0.35f, v.y + 0.25f, v.z + 0.55f);

        // --- camera look ---
        Camera cam = UnityEngine.Object.FindFirstObjectByType<Camera>(FindObjectsInactive.Include);
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.015f, 0.040f, 0.050f, 1f);
        }

        // --- mild fog + brighter gradient ambient tuned for the interior ---
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.040f, 0.060f, 0.070f, 1f);
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.006f;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.190f, 0.250f, 0.270f, 1f);
        RenderSettings.ambientEquatorColor = new Color(0.120f, 0.155f, 0.165f, 1f);
        RenderSettings.ambientGroundColor = new Color(0.060f, 0.075f, 0.075f, 1f);
    }

    private static Material EnsureBackdropMaterial()
    {
        string path = MatDir + "/Mat_Backdrop.mat";
        Shader sh = Shader.Find("VirusLab/Backdrop");
        if (sh == null) sh = AssetDatabase.LoadAssetAtPath<Shader>("Assets/Shaders/Backdrop.shader");
        Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(sh);
            AssetDatabase.CreateAsset(m, path);
        }
        m.shader = sh;
        m.SetColor("_TopColor", new Color(0.030f, 0.095f, 0.115f, 1f));
        m.SetColor("_HorizonColor", new Color(0.012f, 0.042f, 0.052f, 1f));
        m.SetColor("_BottomColor", new Color(0.003f, 0.008f, 0.010f, 1f));
        m.SetColor("_GlowColor", new Color(0.085f, 0.300f, 0.260f, 1f));
        m.SetFloat("_GlowStrength", 1.35f);
        EditorUtility.SetDirty(m);
        return m;
    }

    private static void SetupPostProcessing()
    {
        Camera cam = UnityEngine.Object.FindFirstObjectByType<Camera>(FindObjectsInactive.Include);
        if (cam != null)
        {
            var camData = cam.GetComponent<UniversalAdditionalCameraData>();
            if (camData == null) camData = cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
            camData.renderPostProcessing = true;
            camData.antialiasing = AntialiasingMode.None;
            camData.volumeTrigger = cam.transform;
            camData.volumeLayerMask = 1;
            EditorUtility.SetDirty(camData);
        }

        GameObject volGO = FindObj("GlobalVolume");
        if (volGO == null) volGO = new GameObject("GlobalVolume");
        Volume volume = volGO.GetComponent<Volume>();
        if (volume == null) volume = volGO.AddComponent<Volume>();
        volume.isGlobal = true;
        volume.priority = 0f;

        const string profilePath = "Assets/Settings/PostVolumeProfile.asset";
        if (AssetDatabase.LoadAssetAtPath<VolumeProfile>(profilePath) != null)
            AssetDatabase.DeleteAsset(profilePath);
        VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();
        AssetDatabase.CreateAsset(profile, profilePath);

        // Bloom removed: it is a multi-pass GPU-heavy effect and was the main source of
        // startup hitching and fan noise on WebGL laptops.
        Vignette vig = AddVolumeComponent<Vignette>(profile);
        vig.intensity.Override(0.34f);
        vig.smoothness.Override(0.45f);
        vig.color.Override(new Color(0.01f, 0.035f, 0.04f, 1f));

        ColorAdjustments ca = AddVolumeComponent<ColorAdjustments>(profile);
        ca.postExposure.Override(0.02f);
        ca.contrast.Override(14f);
        ca.saturation.Override(8f);
        ca.colorFilter.Override(new Color(0.96f, 1f, 0.97f, 1f));

        Tonemapping tm = AddVolumeComponent<Tonemapping>(profile);
        tm.mode.Override(TonemappingMode.ACES);

        // White balance and chromatic aberration removed: fewer full-screen passes for WebGL.
        foreach (VolumeComponent vc in profile.components)
            if (vc != null) EditorUtility.SetDirty(vc);

        var vo = new SerializedObject(volume);
        SerializedProperty sp = vo.FindProperty("sharedProfile");
        if (sp != null) sp.objectReferenceValue = profile;
        vo.ApplyModifiedProperties();

        EditorUtility.SetDirty(profile);
        EditorUtility.SetDirty(volume);
        AssetDatabase.SaveAssets();
    }

    private static T AddVolumeComponent<T>(VolumeProfile profile) where T : VolumeComponent
    {
        T comp = profile.Add<T>(true);
        comp.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
        AssetDatabase.AddObjectToAsset(comp, profile);
        return comp;
    }

    private static void OptimizeEnvironmentTextures()
    {
        // The room kit ships 2048 px textures that WebGL compiles to ASTC 6x6, which desktop
        // browsers cannot sample natively and decompress on CPU at startup (long freezes and
        // high memory use). Use DXT5 at 512 px for WebGL instead: fast upload, small memory.
        string[] roots =
        {
            "Assets/LabEnvironment/3D Scifi Kit Starter Kit_HD/Textures",
            "Assets/Textures"
        };
        int optimized = 0;
        foreach (string root in roots)
        {
            if (!AssetDatabase.IsValidFolder(root)) continue;
            int targetSize = root.Contains("LabEnvironment") ? 256 : 512;
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { root });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;
                TextureImporterPlatformSettings ps = importer.GetPlatformTextureSettings("WebGL");
                if (ps.overridden && ps.maxTextureSize == targetSize &&
                    ps.format == TextureImporterFormat.DXT5 &&
                    ps.textureCompression == TextureImporterCompression.Compressed)
                    continue;
                ps.name = "WebGL";
                ps.overridden = true;
                ps.maxTextureSize = targetSize;
                ps.textureCompression = TextureImporterCompression.Compressed;
                ps.format = TextureImporterFormat.DXT5;
                importer.SetPlatformTextureSettings(ps);
                importer.SaveAndReimport();
                optimized++;
            }
        }
        if (optimized > 0) Debug.Log("VirusLabBuilder: optimized WebGL textures = " + optimized);
    }

    private static void ConfigureUrpAssets()
    {
        // WebGL defaults to the "Mobile" quality level already; keep the light pipeline
        // as the project-wide fallback and make sure it stays frugal for weak hardware.
        var mobile = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset");
        if (mobile != null)
        {
            var so = new SerializedObject(mobile);
            var scale = so.FindProperty("m_RenderScale");
            if (scale != null) scale.floatValue = 0.85f;
            var msaa = so.FindProperty("m_MSAA");
            if (msaa != null) msaa.intValue = 1;
            var hdr = so.FindProperty("m_SupportsHDR");
            if (hdr != null) hdr.boolValue = false;
            var addLights = so.FindProperty("m_AdditionalLightsPerObjectLimit");
            if (addLights != null) addLights.intValue = 2;
            var cookies = so.FindProperty("m_SupportsLightCookies");
            if (cookies != null) cookies.boolValue = false;
            var lightLayers = so.FindProperty("m_SupportsLightLayers");
            if (lightLayers != null) lightLayers.boolValue = false;
            // WebGL2/ANGLE rejects URP/Lit draws that sample the main light shadow map
            // ("Mismatch between texture format and sampler type (shadow)"), which hides the room.
            var mainShadows = so.FindProperty("m_MainLightShadowsSupported");
            if (mainShadows != null) mainShadows.boolValue = false;
            var shadowRes = so.FindProperty("m_MainLightShadowmapResolution");
            if (shadowRes != null) shadowRes.intValue = 1024;
            var shadowDist = so.FindProperty("m_ShadowDistance");
            if (shadowDist != null) shadowDist.floatValue = 30f;
            so.ApplyModifiedProperties();
            AssetDatabase.SaveAssets();
        }

        var defaultRP = GraphicsSettings.defaultRenderPipeline;
        var want = mobile != null ? mobile : null;
        if (!ReferenceEquals(defaultRP, want) && want != null)
        {
            GraphicsSettings.defaultRenderPipeline = want;
        }
    }

    // ------------------------------------------------------------------ materials / data / font

    private static Material MakeMat(string name, string shaderName, Color baseCol, Color rimCol, float rimPower, float rimStrength, float specStrength, Color emission)
    {
        string path = MatDir + "/" + name + ".mat";
        Shader sh = Shader.Find(shaderName);
        if (sh == null)
            sh = AssetDatabase.LoadAssetAtPath<Shader>("Assets/Shaders/" + (shaderName.EndsWith("XRay") ? "VirusXRay.shader" : "VirusSurface.shader"));
        if (sh == null) throw new Exception("Shader not found: " + shaderName);

        Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(sh);
            AssetDatabase.CreateAsset(m, path);
        }
        m.shader = sh;
        m.SetColor("_BaseColor", baseCol);
        m.SetColor("_RimColor", rimCol);
        m.SetFloat("_RimPower", rimPower);
        m.SetFloat("_RimStrength", rimStrength);
        if (m.HasProperty("_SpecStrength")) m.SetFloat("_SpecStrength", specStrength);
        if (m.HasProperty("_Emission")) m.SetColor("_Emission", emission);
        if (m.HasProperty("_SectionEnabled")) m.SetFloat("_SectionEnabled", 0f);
        if (m.HasProperty("_SectionPos")) m.SetFloat("_SectionPos", -0.12f);
        EditorUtility.SetDirty(m);
        return m;
    }

    private static void BuildMaterials(out Material matEnvelope, out Material matEnvelopeXRay, out Material matMatrix, out Material matMatrixXRay,
        out Material matSpike, out Material matN, out Material matRna, out Material matP, out Material matL,
        out Material matMembrane, out Material matCytoplasm, out Material matNucleus, out Material matReceptor, out Material matEndosome, out Material matContactGlow)
    {
        matContactGlow = MakeMat("Mat_ContactGlow", "VirusLab/VirusSurface", new Color(0.6f, 1f, 0.85f, 1f), new Color(0.85f, 1f, 0.95f, 1f), 2f, 0.9f, 0.2f, new Color(0.35f, 0.9f, 0.55f, 1f));
        matEnvelope = MakeMat("Mat_Envelope", "VirusLab/VirusSurface", new Color(0.16f, 0.48f, 0.80f, 1f), new Color(0.55f, 0.86f, 1f, 1f), 3.2f, 0.55f, 0.55f, Color.black);
        matEnvelopeXRay = MakeMat("Mat_Envelope_XRay", "VirusLab/VirusXRay", new Color(0.30f, 0.70f, 1f, 0.15f), new Color(0.8f, 1f, 1f, 0.95f), 2.4f, 1.1f, 0f, Color.black);
        matMatrix = MakeMat("Mat_Matrix", "VirusLab/VirusSurface", new Color(0.95f, 0.50f, 0.15f, 1f), new Color(1f, 0.78f, 0.4f, 1f), 3f, 0.45f, 0.30f, Color.black);
        matMatrixXRay = MakeMat("Mat_Matrix_XRay", "VirusLab/VirusXRay", new Color(1f, 0.60f, 0.20f, 0.20f), new Color(1f, 0.85f, 0.5f, 0.95f), 2.4f, 1.0f, 0f, Color.black);
        matSpike = MakeMat("Mat_SpikesG", "VirusLab/VirusSurface", new Color(1f, 0.82f, 0.25f, 1f), new Color(1f, 0.95f, 0.6f, 1f), 2.6f, 0.6f, 0.65f, Color.black);
        matN = MakeMat("Mat_NucleocapsidN", "VirusLab/VirusSurface", new Color(0.50f, 0.82f, 0.28f, 1f), new Color(0.85f, 1f, 0.55f, 1f), 3f, 0.45f, 0.35f, Color.black);
        matRna = MakeMat("Mat_RNA", "VirusLab/VirusSurface", new Color(0.92f, 0.22f, 0.36f, 1f), new Color(1f, 0.55f, 0.62f, 1f), 2.6f, 0.55f, 0.35f, Color.black);
        matP = MakeMat("Mat_ProteinP", "VirusLab/VirusSurface", new Color(0.66f, 0.40f, 0.95f, 1f), new Color(0.85f, 0.70f, 1f, 1f), 3f, 0.45f, 0.35f, Color.black);
        matL = MakeMat("Mat_ProteinL", "VirusLab/VirusSurface", new Color(0.88f, 0.16f, 0.18f, 1f), new Color(1f, 0.50f, 0.45f, 1f), 3f, 0.45f, 0.35f, Color.black);
        matMembrane = MakeMat("Mat_Membrane", "VirusLab/VirusXRay", new Color(0.08f, 0.55f, 0.45f, 0.10f), new Color(0.40f, 1f, 0.80f, 0.50f), 2.0f, 0.9f, 0f, Color.black);
        matCytoplasm = MakeMat("Mat_Cytoplasm", "VirusLab/VirusXRay", new Color(0.06f, 0.36f, 0.32f, 0.09f), new Color(0.22f, 0.72f, 0.58f, 0.22f), 1.6f, 0.35f, 0f, Color.black);
        matNucleus = MakeMat("Mat_Nucleus", "VirusLab/VirusXRay", new Color(0.45f, 0.28f, 0.78f, 0.22f), new Color(0.80f, 0.62f, 1f, 0.60f), 2.0f, 0.7f, 0f, Color.black);
        matReceptor = MakeMat("Mat_Receptor", "VirusLab/VirusSurface", new Color(0.20f, 0.82f, 0.62f, 1f), new Color(0.55f, 1f, 0.85f, 1f), 3f, 0.5f, 0.35f, Color.black);
        matEndosome = MakeMat("Mat_Endosome", "VirusLab/VirusXRay", new Color(0.42f, 0.70f, 0.95f, 0.16f), new Color(0.8f, 0.95f, 1f, 0.9f), 2.2f, 0.9f, 0f, Color.black);
    }

    private static void FixInstrumentMaterials()
    {
        Shader lit = Shader.Find("Universal Render Pipeline/Lit");
        if (lit == null) return;
        string[] paths = { "Assets/Materials/Instruments/Cosmic_Retro.mat", "Assets/Materials/Instruments/Cosmic_Retro_Opacity.mat" };
        foreach (string path in paths)
        {
            Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) continue;
            if (m.shader != lit) m.shader = lit;
            // slightly cool tint + gentle emission keeps the desk from turning yellow under warm light
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", new Color(0.82f, 0.90f, 1.0f, 1f));
            if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", new Color(0.07f, 0.08f, 0.09f, 1f));
            m.EnableKeyword("_EMISSION");
            EditorUtility.SetDirty(m);
        }
        AssetDatabase.SaveAssets();
    }

    private static HotspotData EnsureHotspotData(string name, string title, Color accent, Sprite icon, string whatText, string watchText)
    {
        string path = DataDir + "/" + name + ".asset";
        HotspotData data = AssetDatabase.LoadAssetAtPath<HotspotData>(path);
        if (data == null)
        {
            data = ScriptableObject.CreateInstance<HotspotData>();
            AssetDatabase.CreateAsset(data, path);
        }
        data.title = title;
        data.accentColor = accent;
        data.icon = icon;
        data.whatText = whatText;
        data.watchText = watchText;
        data.description = whatText + "\n\n" + watchText;
        EditorUtility.SetDirty(data);
        return data;
    }

    private static void CleanupMissingComponents(Scene scene)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
        }
    }

    private static TMP_FontAsset EnsureCyrillicFont()
    {
        if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath) != null)
            AssetDatabase.DeleteAsset(FontPath);

        Font src = AssetDatabase.LoadAssetAtPath<Font>("Assets/TextMesh Pro/Fonts/LiberationSans.ttf");
        if (src == null)
        {
            Debug.LogWarning("VirusLabBuilder: LiberationSans.ttf not found");
            return null;
        }

        // 64 px SDF atlas at 1024x1024 is sharp enough for 15-40 px UI text and
        // shrinks the font asset in the WebGL build by roughly 4x.
        TMP_FontAsset fa = TMP_FontAsset.CreateFontAsset(src, 64, 8, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
        if (fa == null) return null;

        fa.name = "LiberationSans Cyrillic SDF";
        string chars = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz .,:;!?—–-()[]«»\"'/%+=*<>·•≈→←↓↑…“”„№°±×_";
        string missing;
        bool added = fa.TryAddCharacters(chars, out missing);
        fa.atlasPopulationMode = AtlasPopulationMode.Static;
        if (fa.material != null && fa.material.HasProperty("_Sharpness")) fa.material.SetFloat("_Sharpness", 0.35f);
        Debug.Log("VirusLabBuilder: font add=" + added + " glyphs=" + (fa.characterTable != null ? fa.characterTable.Count : -1) + " missing=" + (missing ?? "").Length);

        AssetDatabase.CreateAsset(fa, FontPath);
        if (fa.material != null)
        {
            fa.material.name = fa.name + " Material";
            AssetDatabase.AddObjectToAsset(fa.material, fa);
        }
        if (fa.atlasTextures != null)
        {
            for (int i = 0; i < fa.atlasTextures.Length; i++)
            {
                Texture2D tex = fa.atlasTextures[i];
                if (tex == null) continue;
                tex.name = fa.name + " Atlas " + i;
                AssetDatabase.AddObjectToAsset(tex, fa);
            }
        }
        EditorUtility.SetDirty(fa);
        AssetDatabase.SaveAssets();
        return fa;
    }

    // ------------------------------------------------------------------ UI sprites

    private static Sprite EnsureRoundedSprite(string fileName, int size, float radius, int border)
    {
        string path = SpriteDir + "/" + fileName + ".png";
        WriteRoundedPng(Path.GetFullPath(path), size, radius);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100f;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            TextureImporterSettings settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMode = (int)SpriteImportMode.Single;
            settings.spriteBorder = new Vector4(border, border, border, border);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static Sprite EnsureIconSprite(string name, Func<float, float, float> sdf)
    {
        string path = SpriteDir + "/" + name + ".png";
        string abs = Path.GetFullPath(path);
        const int size = 128;
        Directory.CreateDirectory(SpriteDir);
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color[] px = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float fx = x + 0.5f;
                float fy = y + 0.5f;
                float d = sdf(fx, fy);
                float a = Mathf.Clamp01(0.5f - d / 1.6f);
                px[y * size + x] = new Color(1f, 1f, 1f, a);
            }
        }
        tex.SetPixels(px);
        tex.Apply();
        File.WriteAllBytes(abs, tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);

        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100f;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static float SdCircle(float x, float y, float cx, float cy, float r)
    {
        float dx = x - cx, dy = y - cy;
        return Mathf.Sqrt(dx * dx + dy * dy) - r;
    }

    private static float SdRing(float x, float y, float cx, float cy, float r, float t)
    {
        return Mathf.Abs(SdCircle(x, y, cx, cy, r)) - t;
    }

    private static float SdSegment(float x, float y, float ax, float ay, float bx, float by, float r)
    {
        float pax = x - ax, pay = y - ay, bax = bx - ax, bay = by - ay;
        float h = Mathf.Clamp01((pax * bax + pay * bay) / (bax * bax + bay * bay));
        float dx = pax - bax * h, dy = pay - bay * h;
        return Mathf.Sqrt(dx * dx + dy * dy) - r;
    }

    private static void WriteRoundedPng(string absPath, int size, float radius)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color[] px = new Color[size * size];
        float half = size * 0.5f;
        const int ss = 4;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float cov = 0f;
                for (int sy = 0; sy < ss; sy++)
                {
                    for (int sx = 0; sx < ss; sx++)
                    {
                        float fx = x + (sx + 0.5f) / ss - half;
                        float fy = y + (sy + 0.5f) / ss - half;
                        float qx = Mathf.Abs(fx) - (half - radius);
                        float qy = Mathf.Abs(fy) - (half - radius);
                        float ox = Mathf.Max(qx, 0f), oy = Mathf.Max(qy, 0f);
                        float dist = Mathf.Sqrt(ox * ox + oy * oy) + Mathf.Min(Mathf.Max(qx, qy), 0f) - radius;
                        if (dist <= 0f) cov += 1f;
                    }
                }
                px[y * size + x] = new Color(1f, 1f, 1f, cov / (ss * ss));
            }
        }
        tex.SetPixels(px);
        tex.Apply();
        File.WriteAllBytes(absPath, tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);
    }

    // ------------------------------------------------------------------ mesh generation

    private static Mesh SaveMesh(Mesh mesh, string path)
    {
        if (AssetDatabase.LoadAssetAtPath<Mesh>(path) != null) AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(mesh, path);
        return mesh;
    }

    private static Mesh BuildBulletMesh(float length, float radius, int segments, int cylRings, int capRings, float concaveDepth)
    {
        float half = length * 0.5f;
        float capCenterX = half - radius;

        var profile = new List<Vector4>();
        for (int i = 0; i <= cylRings; i++)
        {
            float t = (float)i / cylRings;
            profile.Add(new Vector4(Mathf.Lerp(-half, capCenterX, t), radius, 0f, 1f));
        }
        for (int i = 1; i <= capRings; i++)
        {
            float phi = Mathf.PI * 0.5f * i / capRings;
            profile.Add(new Vector4(capCenterX + Mathf.Sin(phi) * radius, Mathf.Cos(phi) * radius, Mathf.Sin(phi), Mathf.Cos(phi)));
        }

        var verts = new List<Vector3>();
        var norms = new List<Vector3>();
        var tris = new List<int>();

        int rings = profile.Count;
        for (int i = 0; i < rings; i++)
        {
            Vector4 p = profile[i];
            for (int s = 0; s < segments; s++)
            {
                float a = 2f * Mathf.PI * s / segments;
                float c = Mathf.Cos(a), sn = Mathf.Sin(a);
                verts.Add(new Vector3(p.x, p.y * c, p.y * sn));
                norms.Add(new Vector3(p.z, p.w * c, p.w * sn).normalized);
            }
        }

        for (int i = 0; i < rings - 1; i++)
        {
            for (int s = 0; s < segments; s++)
            {
                int a0 = i * segments + s;
                int a1 = i * segments + (s + 1) % segments;
                int b0 = a0 + segments;
                int b1 = a1 + segments;
                tris.Add(a0); tris.Add(b0); tris.Add(a1);
                tris.Add(a1); tris.Add(b0); tris.Add(b1);
            }
        }

        int centerIndex = verts.Count;
        verts.Add(new Vector3(-half + concaveDepth, 0f, 0f));
        norms.Add(Vector3.left);
        int firstRing = verts.Count;
        int rimRing = -1;
        for (int s = 0; s < segments; s++)
        {
            float a = 2f * Mathf.PI * s / segments;
            verts.Add(new Vector3(-half, radius * Mathf.Cos(a), radius * Mathf.Sin(a)));
            norms.Add(Vector3.left);
            if (s == 0) rimRing = verts.Count - 1;
        }
        for (int s = 0; s < segments; s++)
        {
            tris.Add(centerIndex);
            tris.Add(firstRing + (s + 1) % segments);
            tris.Add(firstRing + s);
        }
        // rim ring duplicates at s==0 unused variable guard
        if (rimRing < 0) rimRing = firstRing;

        var mesh = new Mesh { name = "VirionBullet" };
        mesh.SetVertices(verts);
        mesh.SetNormals(norms);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateBounds();
        return mesh;
    }

    private static Mesh BuildHelixMesh(float xStart, float length, float coilRadius, float tubeRadius, float turns, int steps, int sides)
    {
        var verts = new List<Vector3>();
        var norms = new List<Vector3>();
        var tris = new List<int>();

        for (int i = 0; i <= steps; i++)
        {
            float t = (float)i / steps;
            float ang = turns * 2f * Mathf.PI * t;
            Vector3 p = new Vector3(xStart + length * t, Mathf.Cos(ang) * coilRadius, Mathf.Sin(ang) * coilRadius);
            Vector3 d = new Vector3(length, -Mathf.Sin(ang) * coilRadius * turns * 2f * Mathf.PI, Mathf.Cos(ang) * coilRadius * turns * 2f * Mathf.PI);
            Vector3 T = d.normalized;
            Vector3 N = Vector3.Cross(T, Vector3.up).normalized;
            if (N.sqrMagnitude < 0.01f) N = Vector3.Cross(T, Vector3.right).normalized;
            Vector3 B = Vector3.Cross(T, N).normalized;

            for (int s = 0; s < sides; s++)
            {
                float a = 2f * Mathf.PI * s / sides;
                Vector3 dir = Mathf.Cos(a) * N + Mathf.Sin(a) * B;
                verts.Add(p + dir * tubeRadius);
                norms.Add(dir);
            }
        }

        for (int i = 0; i < steps; i++)
        {
            for (int s = 0; s < sides; s++)
            {
                int a0 = i * sides + s;
                int a1 = i * sides + (s + 1) % sides;
                int b0 = a0 + sides;
                int b1 = a1 + sides;
                tris.Add(a0); tris.Add(b0); tris.Add(a1);
                tris.Add(a1); tris.Add(b0); tris.Add(b1);
            }
        }

        var mesh = new Mesh { name = "VirionRNA" };
        mesh.SetVertices(verts);
        mesh.SetNormals(norms);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateBounds();
        return mesh;
    }

    private static Mesh BuildNBeadsMesh(float xStart, float length, float coilRadius, float turns, int beads, float beadRadius)
    {
        var verts = new List<Vector3>();
        var norms = new List<Vector3>();
        var tris = new List<int>();
        for (int i = 0; i < beads; i++)
        {
            float t = (i + 0.5f) / beads;
            float ang = turns * 2f * Mathf.PI * t;
            Vector3 c = new Vector3(xStart + length * t, Mathf.Cos(ang) * coilRadius, Mathf.Sin(ang) * coilRadius);
            AddSphere(verts, norms, tris, c, beadRadius, 4, 5);
        }
        var mesh = new Mesh { name = "VirionNProtein" };
        mesh.SetVertices(verts);
        mesh.SetNormals(norms);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateBounds();
        return mesh;
    }

    private static Mesh BuildBlobsMesh(Vector4[] blobs)
    {
        var verts = new List<Vector3>();
        var norms = new List<Vector3>();
        var tris = new List<int>();
        foreach (Vector4 b in blobs)
            AddSphere(verts, norms, tris, new Vector3(b.x, b.y, b.z), b.w, 6, 8);
        var mesh = new Mesh { name = "VirionBlob" };
        mesh.SetVertices(verts);
        mesh.SetNormals(norms);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateBounds();
        return mesh;
    }

    private static Mesh BuildCellMesh(float radius, int lon)
    {
        // sphere whose right pole (+X) sits at x = 0; rings get denser near that pole so the endocytosis dimple stays smooth
        var thetas = new List<float>();
        for (int i = 0; i <= 10; i++) thetas.Add(Mathf.Deg2Rad * 24f * i / 10f);
        for (int i = 1; i <= 16; i++) thetas.Add(Mathf.Deg2Rad * Mathf.Lerp(24f, 180f, (float)i / 16f));

        var verts = new List<Vector3>();
        var norms = new List<Vector3>();
        var tris = new List<int>();
        for (int r = 0; r < thetas.Count; r++)
        {
            float th = thetas[r];
            float st = Mathf.Sin(th), ct = Mathf.Cos(th);
            for (int j = 0; j < lon; j++)
            {
                float phi = 2f * Mathf.PI * j / lon;
                Vector3 n = new Vector3(ct, st * Mathf.Cos(phi), st * Mathf.Sin(phi));
                verts.Add(new Vector3(-radius, 0f, 0f) + n * radius);
                norms.Add(n);
            }
        }
        for (int r = 0; r < thetas.Count - 1; r++)
        {
            for (int j = 0; j < lon; j++)
            {
                int a = r * lon + j;
                int b = r * lon + (j + 1) % lon;
                int c = a + lon;
                int d = b + lon;
                tris.Add(a); tris.Add(c); tris.Add(b);
                tris.Add(b); tris.Add(c); tris.Add(d);
            }
        }
        var mesh = new Mesh { name = "NeuronCell" };
        mesh.SetVertices(verts);
        mesh.SetNormals(norms);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateBounds();
        return mesh;
    }

    private static Mesh BuildLowSphereMesh(int lat, int lon)
    {
        var verts = new List<Vector3>();
        var norms = new List<Vector3>();
        var tris = new List<int>();
        AddSphere(verts, norms, tris, Vector3.zero, 1f, lat, lon);
        var mesh = new Mesh { name = "LowSphere" };
        mesh.SetVertices(verts);
        mesh.SetNormals(norms);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateBounds();
        return mesh;
    }

    private static Mesh BuildReceptorMesh()
    {
        var verts = new List<Vector3>();
        var norms = new List<Vector3>();
        var tris = new List<int>();
        AddTaperedCylinder(verts, norms, tris, new Vector3(-0.010f, 0f, 0f), new Vector3(0.010f, 0f, 0f), 0.0034f, 0.0028f, 6);
        var mesh = new Mesh { name = "Receptor" };
        mesh.SetVertices(verts);
        mesh.SetNormals(norms);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateBounds();
        return mesh;
    }

    private static Mesh BuildSpikesMesh(List<Vector3> surfaces, List<Vector3> normals)
    {
        var verts = new List<Vector3>();
        var norms = new List<Vector3>();
        var tris = new List<int>();
        for (int i = 0; i < surfaces.Count; i++)
        {
            Vector3 n = normals[i].normalized;
            Vector3 basePos = surfaces[i] - n * 0.002f;
            Vector3 tip = surfaces[i] + n * 0.0078f;
            AddTaperedCylinder(verts, norms, tris, basePos, tip, 0.0015f, 0.0011f, 5);

            Vector3 up = Mathf.Abs(n.y) < 0.9f ? Vector3.up : Vector3.right;
            Vector3 u = Vector3.Cross(n, up).normalized;
            Vector3 v = Vector3.Cross(n, u).normalized;
            Vector3 headCenter = surfaces[i] + n * 0.0092f;
            for (int k = 0; k < 3; k++)
            {
                float a = k * Mathf.PI * 2f / 3f;
                Vector3 lobe = headCenter + (Mathf.Cos(a) * u + Mathf.Sin(a) * v) * 0.0017f;
                AddSphere(verts, norms, tris, lobe, 0.0023f, 2, 4);
            }
        }
        var mesh = new Mesh { name = "VirionSpikesG" };
        mesh.SetVertices(verts);
        mesh.SetNormals(norms);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateBounds();
        return mesh;
    }

    private static void AddSphere(List<Vector3> verts, List<Vector3> norms, List<int> tris, Vector3 center, float radius, int lat, int lon)
    {
        int baseIndex = verts.Count;
        for (int i = 0; i <= lat; i++)
        {
            float theta = Mathf.PI * i / lat;
            float st = Mathf.Sin(theta), ct = Mathf.Cos(theta);
            for (int j = 0; j < lon; j++)
            {
                float phi = 2f * Mathf.PI * j / lon;
                Vector3 n = new Vector3(st * Mathf.Cos(phi), ct, st * Mathf.Sin(phi));
                verts.Add(center + n * radius);
                norms.Add(n);
            }
        }
        for (int i = 0; i < lat; i++)
        {
            for (int j = 0; j < lon; j++)
            {
                int a = baseIndex + i * lon + j;
                int b = baseIndex + i * lon + (j + 1) % lon;
                int c = baseIndex + (i + 1) * lon + j;
                int d = baseIndex + (i + 1) * lon + (j + 1) % lon;
                tris.Add(a); tris.Add(c); tris.Add(b);
                tris.Add(b); tris.Add(c); tris.Add(d);
            }
        }
    }

    private static void AddTaperedCylinder(List<Vector3> verts, List<Vector3> norms, List<int> tris, Vector3 p0, Vector3 p1, float r0, float r1, int sides)
    {
        Vector3 axis = p1 - p0;
        float len = axis.magnitude;
        if (len < 0.00001f) return;
        axis /= len;

        Vector3 up = Mathf.Abs(axis.y) < 0.99f ? Vector3.up : Vector3.right;
        Vector3 u = Vector3.Cross(axis, up).normalized;
        Vector3 v = Vector3.Cross(axis, u).normalized;

        int baseIndex = verts.Count;
        for (int s = 0; s < sides; s++)
        {
            float a = 2f * Mathf.PI * s / sides;
            Vector3 dir = Mathf.Cos(a) * u + Mathf.Sin(a) * v;
            Vector3 n = (dir + axis * ((r0 - r1) / len)).normalized;
            verts.Add(p0 + dir * r0);
            norms.Add(n);
            verts.Add(p1 + dir * r1);
            norms.Add(n);
        }
        for (int s = 0; s < sides; s++)
        {
            int i0 = baseIndex + s * 2;
            int i1 = baseIndex + ((s + 1) % sides) * 2;
            tris.Add(i0); tris.Add(i0 + 1); tris.Add(i1);
            tris.Add(i1); tris.Add(i0 + 1); tris.Add(i1 + 1);
        }

        int capIndex = verts.Count;
        verts.Add(p1); norms.Add(axis);
        int ringStart = verts.Count;
        for (int s = 0; s < sides; s++)
        {
            float a = 2f * Mathf.PI * s / sides;
            Vector3 dir = Mathf.Cos(a) * u + Mathf.Sin(a) * v;
            verts.Add(p1 + dir * r1);
            norms.Add(axis);
        }
        for (int s = 0; s < sides; s++)
        {
            tris.Add(capIndex);
            tris.Add(ringStart + s);
            tris.Add(ringStart + (s + 1) % sides);
        }
    }

    // ------------------------------------------------------------------ scene helpers

    private static GameObject CreatePrimitive(string name, PrimitiveType type, Transform parent, Vector3 localPos, Quaternion localRot, Vector3 localScale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        Collider col = go.GetComponent<Collider>();
        if (col != null) UnityEngine.Object.DestroyImmediate(col);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localRotation = localRot;
        go.transform.localScale = localScale;
        MeshRenderer r = go.GetComponent<MeshRenderer>();
        if (r != null)
        {
            r.sharedMaterial = mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
        }
        return go;
    }

    private static GameObject CreateMeshObject(string name, Transform parent, Mesh mesh, Material mat)
    {
        GameObject go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
        go.transform.SetParent(parent, false);
        go.GetComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer r = go.GetComponent<MeshRenderer>();
        r.sharedMaterial = mat;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
        return go;
    }

    private static void Place(Component c, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        RectTransform rt = c.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    private static void Place(GameObject go, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        Place(go.transform, anchorMin, anchorMax, pivot, pos, size);
    }

    private static Image StyleImage(GameObject go, Sprite sprite, Color color, bool sliced, bool raycast)
    {
        Image img = go.GetComponent<Image>();
        if (img == null) img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.color = color;
        img.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
        img.raycastTarget = raycast;
        return img;
    }

    private static Image NewImage(Transform parent, string name, Sprite sprite, Color color, bool sliced, bool raycast)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        Image img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.color = color;
        img.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
        img.raycastTarget = raycast;
        return img;
    }

    private static TextMeshProUGUI NewTmp(Transform parent, string name, string text, TMP_FontAsset font, float size, Color color, TextAlignmentOptions align)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = color;
        tmp.alignment = align;
        tmp.raycastTarget = false;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.overflowMode = TextOverflowModes.Overflow;
        return tmp;
    }

    private static void DestroyAllByName(string name)
    {
        GameObject o;
        while ((o = FindObj(name)) != null) UnityEngine.Object.DestroyImmediate(o);
    }

    private static GameObject FindObj(string name)
    {
        foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            Transform t = FindDeep(root.transform, name);
            if (t != null) return t.gameObject;
        }
        return null;
    }

    private static Transform FindDeep(Transform root, string name)
    {
        if (root.name == name) return root;
        for (int i = 0; i < root.childCount; i++)
        {
            Transform res = FindDeep(root.GetChild(i), name);
            if (res != null) return res;
        }
        return null;
    }

    private static void EnsureDir(string assetPath)
    {
        if (AssetDatabase.IsValidFolder(assetPath)) return;
        string parent = Path.GetDirectoryName(assetPath).Replace('\\', '/');
        string folderName = Path.GetFileName(assetPath);
        if (!AssetDatabase.IsValidFolder(parent)) EnsureDir(parent);
        AssetDatabase.CreateFolder(parent, folderName);
    }

    // ------------------------------------------------------------------ builds

    public static void BuildWindows()
    {
        EditorSceneManager.SaveOpenScenes();
        var opts = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = "Build/Windows/Virus.exe",
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };
        var report = BuildPipeline.BuildPlayer(opts);
        Debug.Log("VirusLabBuilder: Windows build -> " + report.summary.result + ", errors " + report.summary.totalErrors + ", size " + report.summary.totalSize);
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            throw new Exception("Windows build failed: " + report.summary.result);
    }

    public static void BuildWebGL()
    {
        EditorSceneManager.SaveOpenScenes();
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Brotli;
        var opts = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = "Build/WebGL",
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };
        var report = BuildPipeline.BuildPlayer(opts);
        Debug.Log("VirusLabBuilder: WebGL build -> " + report.summary.result + ", errors " + report.summary.totalErrors + ", size " + report.summary.totalSize);
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            throw new Exception("WebGL build failed: " + report.summary.result);
        PatchWebGLIndex();
    }

    private static void PatchWebGLIndex()
    {
        string path = "Build/WebGL/index.html";
        if (!File.Exists(path)) return;
        string html = @"<!DOCTYPE html>
<html lang=""ru"">
<head>
  <meta charset=""utf-8"">
  <meta name=""viewport"" content=""width=device-width, initial-scale=1"">
  <link rel=""icon"" href=""data:,"">
  <title>Вирус бешенства — интерактивная 3D-модель</title>
  <style>
    html, body { margin: 0; padding: 0; width: 100%; height: 100%; overflow: hidden; background: #071417; }
    #unity-canvas { width: 100vw; height: 100vh; display: block; background: #071417; outline: none; }
    #loading { position: fixed; inset: 0; display: flex; flex-direction: column; align-items: center; justify-content: center;
      font: 17px/1.4 'Segoe UI', Arial, sans-serif; color: #bfe9dc; background: #071417; z-index: 10; transition: opacity .3s; }
    #loading .bar { width: 320px; height: 6px; margin-top: 14px; background: #123029; border-radius: 3px; overflow: hidden; }
    #loading .fill { width: 0%; height: 100%; background: #6bf2ad; transition: width .15s; }
    #error { position: fixed; inset: 0; display: none; align-items: center; justify-content: center; padding: 24px; text-align: center;
      font: 16px/1.5 'Segoe UI', Arial, sans-serif; color: #ffd9d9; background: #071417; z-index: 20; white-space: pre-wrap; }
    #error a { color: #6bf2ad; }
  </style>
</head>
<body>
  <canvas id=""unity-canvas"" tabindex=""-1""></canvas>
  <div id=""loading""><div>Загрузка модели…</div><div class=""bar""><div class=""fill"" id=""fill""></div></div></div>
  <div id=""error""></div>
  <script src=""Build/WebGL.loader.js""></script>
  <script>
    var canvas = document.querySelector('#unity-canvas');
    var loading = document.getElementById('loading');
    var fill = document.getElementById('fill');
    var error = document.getElementById('error');
    function escapeHtml(s) { return String(s).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;'); }
    function showError(msg) {
      loading.style.display = 'none';
      error.style.display = 'flex';
      var extra = location.protocol === 'file:'
        ? '\n\nСтраница открыта как файл, а Unity WebGL умеет работать только через HTTP. Запустите start-local.bat из папки Build\\WebGL или откройте <a href=""http://127.0.0.1:8080/index.html"">http://127.0.0.1:8080/index.html</a> после запуска сервера.'
        : '\n\nПроверьте, что папка Build лежит рядом с index.html, и обновите страницу.';
      error.innerHTML = 'Не удалось запустить приложение.\n' + escapeHtml(msg) + extra;
    }
    if (!window.createUnityInstance) {
      showError('Не загрузился Build/WebGL.loader.js.');
    } else {
      createUnityInstance(canvas, {
        arguments: [],
        dataUrl: '__DATA_URL__',
        frameworkUrl: '__FRAMEWORK_URL__',
        codeUrl: '__CODE_URL__',
        streamingAssetsUrl: 'StreamingAssets',
        companyName: 'DefaultCompany',
        productName: 'Virus',
        productVersion: '0.1.0',
        devicePixelRatio: Math.min(window.devicePixelRatio || 1, 1.25)
      }, function (progress) { fill.style.width = Math.round(progress * 100) + '%'; })
      .then(function (unityInstance) {
        window.unityInstance = unityInstance;
        loading.style.opacity = '0';
        setTimeout(function () { loading.style.display = 'none'; }, 320);
      })
      .catch(function (message) { showError(message); });
    }
  </script>
</body>
</html>
";
        string[] candidates =
        {
            Path.GetFullPath(Path.Combine(Application.dataPath, "../Build/WebGL")),
            Path.GetFullPath("Build/WebGL"),
            Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "Build/WebGL"))
        };
        string webglDir = candidates[0];
        foreach (string c in candidates)
        {
            if (File.Exists(Path.Combine(c, "Build", "WebGL.loader.js")) || File.Exists(Path.Combine(c, "WebGL.loader.js"))) { webglDir = c; break; }
        }
        string buildSub = File.Exists(Path.Combine(webglDir, "Build", "WebGL.loader.js")) ? "Build/" : "";
        Debug.Log("VirusLabBuilder: PatchWebGLIndex dir=" + webglDir + " sub=" + buildSub + " exists=" + Directory.Exists(webglDir));
        string dataFile = File.Exists(Path.Combine(webglDir, buildSub + "WebGL.data.unityweb")) ? "Build/WebGL.data.unityweb"
            : (File.Exists(Path.Combine(webglDir, buildSub + "WebGL.data.gz")) ? "Build/WebGL.data.gz" : "Build/WebGL.data");
        string frameworkFile = File.Exists(Path.Combine(webglDir, buildSub + "WebGL.framework.js.unityweb")) ? "Build/WebGL.framework.js.unityweb"
            : (File.Exists(Path.Combine(webglDir, buildSub + "WebGL.framework.js.gz")) ? "Build/WebGL.framework.js.gz" : "Build/WebGL.framework.js");
        string codeFile = File.Exists(Path.Combine(webglDir, buildSub + "WebGL.wasm.unityweb")) ? "Build/WebGL.wasm.unityweb"
            : (File.Exists(Path.Combine(webglDir, buildSub + "WebGL.wasm.gz")) ? "Build/WebGL.wasm.gz" : "Build/WebGL.wasm");
        html = html.Replace("__DATA_URL__", dataFile).Replace("__FRAMEWORK_URL__", frameworkFile).Replace("__CODE_URL__", codeFile);
        File.WriteAllText(path, html, new System.Text.UTF8Encoding(false));
    }
}


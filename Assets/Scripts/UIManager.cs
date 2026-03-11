using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private List<TetrisData> tetrisDatas = new List<TetrisData>();
    [SerializeField] private List<TurretData> turretDatas = new List<TurretData>();
    public static UIManager instance;
    private int currentSelectedID = -1;
    private Button lastSelectedButton = null;
    public RectTransform lastSelectedIcon = null;
    public float cardLiftY = 40f;
    public float cardLiftX = 0f;

    public Image healthFillImage;
    public TMPro.TextMeshProUGUI healthText;

    public GameObject tetrisCardPrefab;
    public Transform tetrisCardContainer;
    public int drawCost = 5;
    public Text drawCostText;
    public Button startAttackButton;
    public Button drawCardButton;
    private List<Image> cardContainerImages = new List<Image>();
    public GameObject waveDone;
    public GameObject failScreen;
    public GameObject successScreen;

    [Header("Audio")]
    public AudioSource uiAudioSource;
    public AudioClip buttonClickClip;
    public AudioSource musicSource;
    public GameObject musicLine;

    [Header("Kart Limiti")]
    public int maxTetrisCards = 4;
    public Text cardCountText;
    [Header("Tutorial")]
    public GameObject drawTut, cardTut, text1Tut, turretTut, text2Tut, attackTut;
    private int tutorialStep = 0;
    public bool tutorialLevel = false;


    void Awake()
    {
        instance = this;

        // musicSource atanmamışsa sahnede otomatik bul
        if (musicSource == null)
        {
            AudioSource[] sources = FindObjectsOfType<AudioSource>();
            foreach (var src in sources)
            {
                if (src != uiAudioSource)
                {
                    musicSource = src;
                    break;
                }
            }
        }

        // Müzik AudioListener volume'dan bağımsız çalışsın
        if (musicSource != null)
            musicSource.ignoreListenerVolume = true;

        // PlayerPrefs'ten kayıtlı ses ayarlarını yükle ve uygula
        isSFXMuted = PlayerPrefs.GetInt("SFXMuted", 0) == 1;
        isMusicMuted = PlayerPrefs.GetInt("MusicMuted", 0) == 1;

        AudioListener.volume = isSFXMuted ? 0f : 1f;

        if (musicSource != null)
            musicSource.mute = isMusicMuted;
    }

    void Update()
    {
        // Base destroyed oldu mu kontrol et
        if (BaseScript.instance != null && BaseScript.instance.isDestroyed)
        {
            ShowFailScreen();
        }
        if (Input.GetKeyDown(KeyCode.N))
        {            NextScene();

        }
    }

    public void OnTetrisLocked()
    {
        if (tutorialStep != 2 || !tutorialLevel) return;
        tutorialStep = 3;
        if (text1Tut != null) text1Tut.SetActive(false);
        if (turretTut != null) turretTut.SetActive(true);
    }

    public void OnTurretLocked()
    {
        if (tutorialStep != 4 || !tutorialLevel) return;
        tutorialStep = 5;
        if (text2Tut != null) text2Tut.SetActive(false);
        if (attackTut != null) attackTut.SetActive(true);
    }

    public void ShowFailScreen()
    {
        if (failScreen != null)
        {
            failScreen.SetActive(true);
        }
    }

    public void ShowSuccessScreen()
    {
        if (AdManager.instance != null)
        {
            AdManager.instance.ShowInterstitialAd(() =>
            {
                if (successScreen != null)
                    successScreen.SetActive(true);
            });
        }
        else
        {
            if (successScreen != null)
                successScreen.SetActive(true);
        }
    }

    public void Start()
    {
        // Kaydedilmiş ses durumuna göre ikonları ayarla
        if (line != null) line.SetActive(isSFXMuted);
        if (musicLine != null) musicLine.SetActive(isMusicMuted);

        if (!tutorialLevel)
        {
            drawTut?.SetActive(false);
            cardTut?.SetActive(false);
            text1Tut?.SetActive(false);
            turretTut?.SetActive(false);
            text2Tut?.SetActive(false);
            attackTut?.SetActive(false);
        }

        foreach (var data in turretDatas)
        {
            var prefab = GameManager.instance.GetTurretPrefabByID(data.turretID);
            if (prefab == null) continue;

            TurretObject turret = prefab.GetComponent<TurretObject>();
            if (turret == null) continue;

            data.costValue = turret.cost;
            if (data.costText != null)
                data.costText.text = data.costValue.ToString();
        }


        foreach (var data in turretDatas)
        {
            if (data.button == null) continue;

            // TurretCardSpawner yoksa dinamik olarak ekle (drag sistemi)
            if (!data.button.TryGetComponent(out TurretCardSpawner cardSpawner))
                cardSpawner = data.button.gameObject.AddComponent<TurretCardSpawner>();

            cardSpawner.Initialize(data.turretID, data.costValue);

            TurretData capturedData = data;
            cardSpawner.onBeforeSpawn = () =>
            {
                PlayClickSound();
                if (tutorialStep == 3 && tutorialLevel)
                {
                    tutorialStep = 4;
                    if (turretTut != null) turretTut.SetActive(false);
                    if (text2Tut != null) text2Tut.SetActive(true);
                }
                currentSelectedID = capturedData.turretID;
                if (lastSelectedButton != null)
                    lastSelectedButton.interactable = true;
                lastSelectedButton = capturedData.button;
            };
        }

        // Start Attack ve Draw butonlarına da ses ekle
        if (startAttackButton != null)
            startAttackButton.onClick.AddListener(PlayClickSound);
        if (drawCardButton != null)
            drawCardButton.onClick.AddListener(PlayClickSound);

        // Başlangıçta kart sayısını güncelle
        UpdateCardCountUI();
    }

    private void OnCardClicked(TetrisData data)
    {
        if (EnemyWaveManager.instance.waveRunning) return;

        if (tutorialStep == 1 && tutorialLevel)
        {
            tutorialStep = 2;
            if (cardTut != null) cardTut.SetActive(false);
            if (text1Tut != null) text1Tut.SetActive(true);
        }
        // 🔒 Eğer bu karta daha önce basıldıysa tekrar çalışmasın
        if (data == null || !data.button.interactable)
            return;

        // 🔄 Eğer zaten sahnede bir block varsa, sil
        if (BlockController.instance.CurrentBlock != null && !BlockController.instance.CurrentBlock.GetComponent<TetrisObject>().locked)
        {
            Destroy(BlockController.instance.CurrentBlock);
        }

        // ♻️ Eğer daha önce bir karta basılmışsa, onu tekrar aktif et ve aşağı indir
        if (lastSelectedButton != null)
        {
            lastSelectedButton.interactable = true;
            LowerCard(lastSelectedIcon);
        }

        // ✅ Yeni block oluştur
        currentSelectedID = data.tetrisID;
        var prefab = GameManager.instance.GetTetrisPrefabByID(data.tetrisID);

        if (prefab != null)
        {
            BlockController.instance.SpawnSpecificBlockByID(data.tetrisID);

            // ✅ LINKED CARD BAĞLA
            if (BlockController.instance.CurrentBlock != null)
            {
                BlockController.instance.CurrentBlock.GetComponent<TetrisObject>().linkedCard = data;
            }

            // 🔒 Bu karta tekrar basılamasın
            // data.button.interactable = false;

            // 🔄 Bu kartı "son seçilen" olarak kaydet ve yukarı kaldır
            lastSelectedButton = data.button;
            lastSelectedIcon = data.icon.rectTransform;
            LiftCard(lastSelectedIcon);
        }
    }

    private void LiftCard(RectTransform icon)
    {
        if (icon == null) return;
        icon.anchoredPosition = new Vector2(cardLiftX, cardLiftY);
    }

    public void LowerCard(RectTransform icon)
    {
        if (icon == null) return;
        icon.anchoredPosition = Vector2.zero;

    }

    public void OnTowerCardClicked(int turretID)
    {
        if (EnemyWaveManager.instance.waveRunning) return;
        if (MoneyManager.instance.money < turretDatas.Find(d => d.turretID == turretID).costValue) return;


        var data = turretDatas.Find(d => d.turretID == turretID);
        if (data == null || !data.button.interactable)
            return;

        if (TurretController.instance.CurrentTurret != null && !TurretController.instance.CurrentTurret.GetComponent<TurretObject>().locked)
        {
            Destroy(TurretController.instance.CurrentTurret);
        }

        if (lastSelectedButton != null)
        {
            lastSelectedButton.interactable = true;
        }

        if (tutorialStep == 3 && tutorialLevel)
        {
            tutorialStep = 4;
            if (turretTut != null) turretTut.SetActive(false);
            if (text2Tut != null) text2Tut.SetActive(true);
        }

        currentSelectedID = turretID;
        var prefab = GameManager.instance.GetTurretPrefabByID(turretID);

        if (prefab != null)
        {
            TurretController.instance.SpawnTurret(prefab.gameObject);

            //   data.button.interactable = false;

            lastSelectedButton = data.button;
        }
    }

    public void RemoveTurretCardByID(int turretID)
    {
        var card = turretDatas.Find(d => d.turretID == turretID);
        if (card != null && card.button != null)
        {
            card.button.gameObject.SetActive(false);
        }
    }

    // ✅ ID'ye göre DEĞİL, REFERANSA göre sil
    public void RemoveTetrisCard(TetrisData card)
    {
        if (card == null) return;

        // Listeden kaldır
        tetrisDatas.Remove(card);

        // UI'dan sil
        if (card.button != null)
        {
            Destroy(card.button.gameObject);
        }

        Debug.Log($"🗑️ Kart silindi! (Tetris ID: {card.tetrisID})");
        UpdateCardCountUI();
    }

    public void ReactivateCard(int tetrisID)
    {
        // Önce var olan kartı bul
        var card = tetrisDatas.Find(d => d.tetrisID == tetrisID);

        if (card != null)
        {
            // Kart zaten var, sadece aktif et ve aşağı indir
            card.button.interactable = true;
            card.button.gameObject.SetActive(true);
            LowerCard(card.icon.rectTransform);

            if (lastSelectedButton == card.button)
            {
                lastSelectedButton = null;
                lastSelectedIcon = null;
            }
            Debug.Log($"♻️ Kart tekrar aktif edildi! (Tetris ID: {tetrisID})");
        }
        else
        {
            // Kart silinmişse yeniden oluştur
            Debug.Log($"⚠️ Kart bulunamadı, yeniden oluşturuluyor... (ID: {tetrisID})");
            RecreateCard(tetrisID);
        }
    }

    // 🆕 Kartı yeniden oluştur
    private void RecreateCard(int tetrisID)
    {
        // Kart limiti kontrolü
        if (tetrisDatas.Count >= maxTetrisCards)
        {
            Debug.LogWarning($"⚠️ Maksimum kart sayısına ulaşıldı! ({maxTetrisCards})");
            return;
        }

        var selectedPrefab = GameManager.instance.GetTetrisPrefabByID(tetrisID);
        if (selectedPrefab == null)
        {
            Debug.LogError("❌ Tetris prefab bulunamadı!");
            return;
        }

        var tetrisObj = selectedPrefab.GetComponent<TetrisObject>();
        if (tetrisObj == null)
        {
            Debug.LogError("❌ TetrisObject component bulunamadı!");
            return;
        }

        if (tetrisCardContainer == null)
        {
            Debug.LogError("❌ Tetris Card Container atanmamış!");
            return;
        }

        GameObject newObj = Instantiate(tetrisCardPrefab, tetrisCardContainer);

        newObj.TryGetComponent(out TetrisCardSpawner cardSpawner);
        if (cardSpawner != null)
            cardSpawner.Initialize(tetrisID, GameManager.instance.tetrisCards[tetrisID].sprite);

        Button btn = newObj.GetComponent<Button>();
        Image icon = newObj.transform.GetChild(0).GetComponent<Image>();

        if (btn == null || icon == null)
        {
            Debug.LogError("❌ Button veya Icon bulunamadı!");
            Destroy(newObj);
            return;
        }

        TetrisData newData = new TetrisData
        {
            tetrisID = tetrisID,
            button = btn,
            icon = icon,
        };

        Sprite cardImage = GameManager.instance.GetTetrisCardImageByID(tetrisID);
        if (cardImage != null)
            newData.icon.sprite = cardImage;

        if (cardSpawner != null)
        {
            cardSpawner.onBeforeSpawn = () =>
            {
                PlayClickSound();
                if (tutorialStep == 1 && tutorialLevel)
                {
                    tutorialStep = 2;
                    if (cardTut != null) cardTut.SetActive(false);
                    if (text1Tut != null) text1Tut.SetActive(true);
                }
                currentSelectedID = newData.tetrisID;
                if (lastSelectedButton != null)
                {
                    lastSelectedButton.interactable = true;
                    LowerCard(lastSelectedIcon);
                }
                lastSelectedButton = newData.button;
                lastSelectedIcon = newData.icon.rectTransform;
                LiftCard(lastSelectedIcon);
            };
            cardSpawner.onAfterSpawn = () =>
            {
                if (BlockController.instance.CurrentBlock != null)
                    BlockController.instance.CurrentBlock.GetComponent<TetrisObject>().linkedCard = newData;
            };
        }
        else
        {
            btn.onClick.AddListener(() => { PlayClickSound(); OnCardClicked(newData); });
        }

        tetrisDatas.Add(newData);

        btn.gameObject.SetActive(true);
        btn.interactable = true;

        Debug.Log($"🟩 Kart yeniden oluşturuldu! ID: {tetrisID}");
        UpdateCardCountUI();
    }
    public void ReactivateTurretCard(int turretID)
    {
        var card = turretDatas.Find(d => d.turretID == turretID);
        if (card != null)
        {
            card.button.interactable = true;
            card.button.gameObject.SetActive(true);

            if (lastSelectedButton == card.button)
            {
                lastSelectedButton = null;
            }
        }
    }
    public void StartAttack()
    {
        if (tutorialStep == 5 && tutorialLevel)
        {
            tutorialStep = 6;
            if (attackTut != null) attackTut.SetActive(false);
        }

        if (startAttackButton != null)
            StartCoroutine(AttackButtonAnimation());

        // 🆕 Eğer sahnede lock olmamış tetris varsa, kartına geri koy
        if (BlockController.instance != null && BlockController.instance.CurrentBlock != null)
        {
            TetrisObject tetris = BlockController.instance.CurrentBlock.GetComponent<TetrisObject>();
            if (tetris != null && !tetris.locked)
            {
                tetris.DemolishTetris();

                if (CamController.instance != null)
                {
                    CamController.instance.canMove = true;
                }
            }
        }

        // 🆕 Aynı şekilde lock olmamış turret varsa temizle
        if (TurretController.instance != null && TurretController.instance.CurrentTurret != null)
        {
            TurretObject turret = TurretController.instance.CurrentTurret.GetComponent<TurretObject>();
            if (turret != null && !turret.locked)
            {
                ReactivateTurretCard(turret.turretID);
                Destroy(TurretController.instance.CurrentTurret);
                TurretController.instance.ClearActiveTurret();

                if (CamController.instance != null)
                {
                    CamController.instance.canMove = true;
                }
            }
        }

        EnemyWaveManager.instance.StartNextWave();
    }

    private IEnumerator AttackButtonAnimation()
    {
        RectTransform rt = startAttackButton.GetComponent<RectTransform>();
        Vector3 originalScale = rt.localScale;

        // Küçül
        float duration = 0.1f;
        float elapsed = 0f;
        Vector3 targetScale = originalScale * 0.85f;

        while (elapsed < duration)
        {
            rt.localScale = Vector3.Lerp(originalScale, targetScale, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        // Büyü (geri dön)
        elapsed = 0f;
        while (elapsed < duration)
        {
            rt.localScale = Vector3.Lerp(targetScale, originalScale, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        rt.localScale = originalScale;
    }
    public void DrawNewTetrisCard()
    {
        if (EnemyWaveManager.instance.waveRunning) return;
        if (MoneyManager.instance.money <= 0 || MoneyManager.instance.money < drawCost) return;

        // Kart limiti kontrolü
        if (tetrisDatas.Count >= maxTetrisCards)
        {
            Debug.LogWarning($"⚠️ Maksimum kart sayısına ulaşıldı! ({maxTetrisCards})");
            return;
        }

        if (tutorialStep == 0 && tutorialLevel)
        {
            tutorialStep = 1;
            if (drawTut != null) drawTut.SetActive(false);
            if (cardTut != null) cardTut.SetActive(true);
        }

        MoneyManager.instance.money -= drawCost;
        MoneyManager.instance.UpdateUI();
        if (GameManager.instance.tetrisCards == null || GameManager.instance.tetrisCards.Count == 0)
        {
            Debug.LogError("❌ GameManager.tetrisCards listesi boş veya atanmamış!");
            return;
        }

        int randomID = UnityEngine.Random.Range(0, GameManager.instance.tetrisCards.Count);

        var selectedPrefab = GameManager.instance.GetTetrisPrefabByID(randomID);
        if (selectedPrefab == null)
        {
            Debug.LogError("❌ Tetris prefab bulunamadı!");
            return;
        }

        var tetrisObj = selectedPrefab.GetComponent<TetrisObject>();
        if (tetrisObj == null)
        {
            Debug.LogError("❌ TetrisObject component bulunamadı!");
            return;
        }

        int id = randomID;
        if (tetrisCardContainer == null)
        {
            Debug.LogError("❌ Tetris Card Container atanmamış!");
            return;
        }

        GameObject newObj = Instantiate(tetrisCardPrefab, tetrisCardContainer);

        newObj.TryGetComponent(out TetrisCardSpawner cardSpawner);
        if (cardSpawner != null)
            cardSpawner.Initialize(randomID, GameManager.instance.tetrisCards[randomID].sprite);

        Button btn = newObj.GetComponent<Button>();
        Image icon = newObj.transform.GetChild(0).GetComponent<Image>();

        if (btn == null || icon == null)
        {
            Debug.LogError("❌ Button veya Icon bulunamadı!");
            Destroy(newObj);
            return;
        }

        TetrisData newData = new TetrisData
        {
            tetrisID = id,
            button = btn,
            icon = icon,
        };

        Sprite cardImage = GameManager.instance.GetTetrisCardImageByID(id);
        if (cardImage != null)
            newData.icon.sprite = cardImage;

        if (cardSpawner != null)
        {
            cardSpawner.onBeforeSpawn = () =>
            {
                PlayClickSound();
                if (tutorialStep == 1 && tutorialLevel)
                {
                    tutorialStep = 2;
                    if (cardTut != null) cardTut.SetActive(false);
                    if (text1Tut != null) text1Tut.SetActive(true);
                }
                currentSelectedID = newData.tetrisID;
                if (lastSelectedButton != null)
                {
                    lastSelectedButton.interactable = true;
                    LowerCard(lastSelectedIcon);
                }
                lastSelectedButton = newData.button;
                lastSelectedIcon = newData.icon.rectTransform;
                LiftCard(lastSelectedIcon);
            };
            cardSpawner.onAfterSpawn = () =>
            {
                if (BlockController.instance.CurrentBlock != null)
                    BlockController.instance.CurrentBlock.GetComponent<TetrisObject>().linkedCard = newData;
            };
        }
        else
        {
            btn.onClick.AddListener(() => { PlayClickSound(); OnCardClicked(newData); });
        }

        tetrisDatas.Add(newData);

        // ✅ Kartın image'ına cardContainerSprite ata
        Image btnImage = btn.GetComponent<Image>();

        btn.gameObject.SetActive(true);
        btn.interactable = true;

        Debug.Log($"🟩 Yeni kart üretildi! ID: {id}");
        UpdateCardCountUI();
    }

    // Kart sayısını UI'da güncelle ve draw butonunu kontrol et
    public void UpdateCardCountUI()
    {
        if (cardCountText != null)
        {
            cardCountText.text = $"{tetrisDatas.Count}/{maxTetrisCards}";
        }

        // Limite ulaşıldıysa draw butonunu devre dışı bırak
        if (drawCardButton != null)
        {
            bool canDraw = tetrisDatas.Count < maxTetrisCards && !EnemyWaveManager.instance.waveRunning;
            drawCardButton.interactable = canDraw;
        }
    }

    public void SetWaveButtonsInteractable(bool interactable)
    {
        float alpha = interactable ? 1f : 0.4f;

        // Start Attack butonu
        if (startAttackButton != null)
            startAttackButton.interactable = interactable;

        // Draw Card butonu
        if (drawCardButton != null)
            drawCardButton.interactable = interactable;

        // Ortak kart container sprite kullanan tüm image'lar
        foreach (var img in cardContainerImages)
        {
            SetImageAlpha(img, alpha);
        }

        // Tetris kartları
        foreach (var data in tetrisDatas)
        {
            if (data.button != null)
            {
                data.button.interactable = interactable;
                SetImageAlpha(data.icon, alpha);

            }
        }

        // Turret kartları
        foreach (var data in turretDatas)
        {
            if (data.button != null)
            {
                data.button.interactable = interactable;
                if (data.icon != null && data.icon.transform.childCount > 0)
                    SetImageAlpha(data.icon.transform.GetChild(0).GetComponent<Image>(), alpha);
            }
        }
    }

    // Para yetmiyorsa turret kartlarını devre dışı bırak
    public void UpdateTurretCardsAffordability()
    {
        int currentMoney = MoneyManager.instance.money;
        foreach (var data in turretDatas)
        {
            if (data.button == null) continue;
            bool canAfford = currentMoney >= data.costValue;
            data.button.interactable = canAfford;
            SetImageAlpha(data.icon, canAfford ? 1f : 0.4f);
        }

        // Draw kartı için para kontrolü
        if (drawCardButton != null)
        {
            bool canDraw = currentMoney >= drawCost && tetrisDatas.Count < maxTetrisCards && !EnemyWaveManager.instance.waveRunning;
            drawCardButton.interactable = canDraw;
            SetImageAlpha(drawCardButton.transform.GetChild(0).GetComponent<Image>(), canDraw ? 1f : 0.4f);
        }
    }

    private void SetImageAlpha(Image image, float alpha)
    {
        if (image == null)
        {
            Debug.LogWarning("SetImageAlpha: Image null!");
            return;
        }
        Color c = image.color;
        c.a = alpha;
        image.color = c;
        Debug.Log($"SetImageAlpha: {image.gameObject.name} -> alpha: {alpha}");

    }
    public void NextScene()
    {
        PlayClickSound();
        int nextIndex = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex + 1;

        // Son leveli bitirdiyse başa dön
        if (nextIndex >= UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings)
        {
            PlayerPrefs.SetInt("SavedLevel", 0);
            nextIndex = 0;
        }

        UnityEngine.SceneManagement.SceneManager.LoadScene(nextIndex);
    }

    private bool isSFXMuted = false;
    private bool isMusicMuted = false;
    public GameObject line;

    // SFX tuşu — müzik hariç tüm sesleri kapatır/açar
    public void SetSounds()
    {
        isSFXMuted = !isSFXMuted;
        PlayerPrefs.SetInt("SFXMuted", isSFXMuted ? 1 : 0);
        AudioListener.volume = isSFXMuted ? 0f : 1f;

        // musicSource her zaman AudioListener'dan bağımsız olsun ve kendi durumunu korusun
        if (musicSource != null)
        {
            musicSource.ignoreListenerVolume = true;
            musicSource.mute = isMusicMuted;
        }

        if (line != null) line.SetActive(isSFXMuted);
    }

    // Müzik tuşu — sadece arka plan müziğini kapatır/açar
    public void ToggleMusic()
    {
        isMusicMuted = !isMusicMuted;
        PlayerPrefs.SetInt("MusicMuted", isMusicMuted ? 1 : 0);

        if (musicSource != null)
            musicSource.mute = isMusicMuted;

        if (musicLine != null)
            musicLine.SetActive(isMusicMuted);
    }
    public void PlayClickSound()
    {
        if (uiAudioSource != null && buttonClickClip != null)
            uiAudioSource.PlayOneShot(buttonClickClip);
    }

    [Serializable]
    public class TetrisData
    {
        public int tetrisID;
        public Button button;
        public Image icon;


    }
    [Serializable]
    public class TurretData
    {
        public int turretID;
        public Button button;
        public Image icon;
        public TMP_Text costText;
        public int costValue;
    }


}

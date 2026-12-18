using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using System.IO;
using SFB;
#if UNITY_EDITOR
using UnityEditor;
#endif

//monobehaviour allows for script to be attached to a GameObject in unity
public class PhotosAppController : MonoBehaviour{
    private List<Texture2D> photos = new List<Texture2D>();

    private Texture2D selectedPhoto;
    private GameObject selectedPhotoButton;
    public Transform galleryArea;
    public GameObject photoButtonPrefab;
    public RawImage photoPreview;
    public Image desktopWallpaper;
    public GameObject wallpaperConfirmationPanel;
    public TMP_Text statusText;
//unit calls Start when component is active
    void Start(){
        //load the built in photos and also create gallery
        InitializePhotosApp();
    }
    void Update(){

    }
    //prepares photo app when it is first opened
    
    public void InitializePhotosApp(){
        photos.Clear();
        LoadPhotos();
        CreateGalleryButtons();
        UpdateStatus("Photos application is now ready!");
    }
    //loads all built in images from the photos under assets
    private void LoadPhotos(){
        Texture2D[] loadedPhotos = Resources.LoadAll<Texture2D>("Photos");
    //goes through each loaded photo
        foreach(Texture2D photo in loadedPhotos){
            photos.Add(photo);
        }
        Debug.Log("Loaded " + photos.Count + " photos!");
    }

    //create button for everything in gallery
    private void CreateGalleryButtons(){
        foreach(Texture2D photo in photos){
            GameObject photoButton = Instantiate( photoButtonPrefab, galleryArea);
            photoButton.name = photo.name;
            Image buttonImage = photoButton.GetComponent<Image>();

            if (buttonImage != null){
                buttonImage.sprite = Sprite.Create(photo, new Rect(0,0,photo.width, photo.height), new Vector2(0.5f, 0.5f));

                buttonImage.preserveAspect = true;
            }
            Button button = photoButton.GetComponent<Button>();

            if (button != null){
                button.onClick.AddListener(() => SelectPhoto(photo, photoButton));
            }
            else{
                Debug.LogError("Photo button has a missing button part!!");
            }
        }
    }
    //runs when the user clicks a photo in the gallery and then saves the photo the user selected
    private void SelectPhoto(Texture2D photo, GameObject photoButton){
        selectedPhoto = photo;

        if(selectedPhotoButton != null){
            Outline oldOutline = selectedPhotoButton.GetComponent<Outline>();
            if(oldOutline != null){
                Destroy(oldOutline);
            }
        }
        selectedPhotoButton = photoButton;
        Outline outline = selectedPhotoButton.GetComponent<Outline>();

        if(outline == null){
            outline = selectedPhotoButton.AddComponent<Outline>();
        }
        outline.effectColor = new Color(0.1f, 0.45f, 1f, 1f);
        outline.effectDistance = new Vector2(5f, 5f);

        if(photoPreview != null){
            photoPreview.texture = photo;
        }
        UpdateStatus("Selected: " + photo.name);
    }
    //changes the message displayed at the bottom of the photos app
    private void UpdateStatus(string message){
        if(statusText != null){
            statusText.text = message;
        }
    }
    //this function is called when the user clicks the Apply wallpaper button
    public void ApplyWallpaper(){
        if(selectedPhoto == null){
            UpdateStatus ("Please select a photo.");
            return; 
        }
        //checks whether the confirmation popup exists
        if (wallpaperConfirmationPanel != null){
            wallpaperConfirmationPanel.SetActive(true);
        }else{
            UpdateStatus("The confirmation panel is not found!!");
        }
    }
    //runs when the user clicks confirm when prompted
    public void ConfirmWallpaper(){
        if(selectedPhoto == null){
            UpdateStatus("Please make sure to choose a photo first");
            return;
        }
    //check whether the desktop wallpaper exists
        if (desktopWallpaper != null){
            Sprite wallpaperSprite = Sprite.Create(selectedPhoto, new Rect(0,0, selectedPhoto.width, 
            selectedPhoto.height), new Vector2(0.5f, 0.5f));

            desktopWallpaper.sprite = wallpaperSprite;
            desktopWallpaper.preserveAspect = true;
            wallpaperConfirmationPanel.SetActive(false);

            UpdateStatus("Wallpaper update successful!");
        }else{
            UpdateStatus("Desktop wallpaper not found; unsuccessful");
        }
    }
    //this runs the user clicks cancel when prompted
    public void CancelWallpaper(){
        if (wallpaperConfirmationPanel != null){
            wallpaperConfirmationPanel.SetActive(false);
        }
        UpdateStatus("Wallpaper change cancelled!");
    }
    //this function allows the user to browse and upload an image if they want to
    public void UploadPhotos(){
        string path ="";
        #if UNITY_EDITOR
        path = EditorUtility.OpenFilePanel("Choose a Photo", "", "png,jpg,jpeg");
        #else
        var extensions = new[]{
            new ExtensionFilter("Image Files","png", "jpg", "jpeg")
        };
        string[] paths = StandaloneFileBrowser.OpenFilePanel("Choose a Photo", "", extensions, false);
        if(paths.Length > 0){
            path = paths[0];
        } 
        #endif
//checks that the user actually selected file
        if(!string.IsNullOrEmpty(path)){
            byte[] imageData = File.ReadAllBytes(path);
            Texture2D uploadedPhoto = new Texture2D (2,2);
            bool imageLoaded = uploadedPhoto.LoadImage(imageData);

            if(imageLoaded){
                uploadedPhoto.name = Path.GetFileNameWithoutExtension(path);

                photos.Add(uploadedPhoto);
                CreatePhotoButton(uploadedPhoto);

                GameObject newButton = galleryArea.GetChild(galleryArea.childCount -1).gameObject;

                SelectPhoto(uploadedPhoto, newButton);
                UpdateStatus("Photo has been uploaded sucessfully");
            }else{
                Destroy(uploadedPhoto);
                UpdateStatus("Cannot load this image.");
            
            }
        }
    }
    //creates a new gallery for the uploaded photo from the user
    private void CreatePhotoButton(Texture2D photo){
        GameObject photoButton = Instantiate(photoButtonPrefab, galleryArea);
        photoButton.name = photo.name;

        Image buttonImage = photoButton.GetComponent<Image>();
        if (buttonImage != null){
            buttonImage.sprite = Sprite.Create(photo, new Rect(0, 0, photo.width, photo.height), new Vector2(0.5f, 0.5f));
            buttonImage.preserveAspect = true;
        }
        Button button = photoButton.GetComponent<Button>();

        if (button != null){
            button.onClick.AddListener(() => SelectPhoto(photo, photoButton));
        }
    }
}



using UnityEngine;
using Firebase;
using Firebase.Database;
using Firebase.Extensions;
using Firebase.Auth;
using TMPro;
using System;

public class databaseScript : MonoBehaviour
{
    public TMP_InputField Username;
    public TMP_InputField Email;
    public TMP_InputField Password;
    public TMP_Text errorMessage;

    private DatabaseReference playerListenerReference;


    public void Start()
    {
        FirebaseAuth.DefaultInstance.StateChanged += AuthStateChangedHandler;
    }

    private void AuthStateChangedHandler(object sender, EventArgs e)
    {
        if (FirebaseAuth.DefaultInstance.CurrentUser != null)
        {
            var user = FirebaseAuth.DefaultInstance.CurrentUser;

            Debug.Log($"Current user is: {user.Email} ({user.UserId})");
            // SceneManager.LoadScene("GameScene");
        }
        else
        {
            Debug.Log("User is not logged in!");
        }
    }

    // Helps CRUD scripts identify current user ID to reference
    private DatabaseReference GetCurrentPlayerReference()
    {
        var user = FirebaseAuth.DefaultInstance.CurrentUser;

        if (user == null)
        {
            Debug.LogWarning("CRUD Cancelled: no user is logged in!");
            return null;
        }

        Debug.Log($"CRUD using user ID: {user.UserId}");

        return FirebaseDatabase.DefaultInstance
            .GetReference("players") // same as RootReference.Child("player")
            .Child(user.UserId);
    }

    private bool CheckInputs()
    {
        // Clear errors first
        if (Username.text.Length == 0)
        {
            errorMessage.text = "Please enter a username";
            return false;
        }
        if (Email.text.Length == 0)
        {
            errorMessage.text = "Please enter an email address";
            return false;
        }
        else if (Password.text.Length == 0)
        {
            errorMessage.text = "Please enter a password";
            return false;
        }
        else if (Password.text.Length < 8)
        {
            errorMessage.text = "Please enter a password of at least 8 characters";
            return false;
        }
        return true;
    }

    public void Signup()
    {
        if (CheckInputs() == false) return; // Stop processing if CheckInput() is false

        FirebaseAuth
            .DefaultInstance
            .CreateUserWithEmailAndPasswordAsync(Email.text, Password.text)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted)
                {
                    Debug.Log(task.Exception);
                    errorMessage.text = task.Exception.Message;

                    var firebaseException = task.Exception.GetBaseException() as FirebaseException;
                    var authError = (AuthError)firebaseException.ErrorCode;

                    switch (authError)
                    {
                        case AuthError.MissingEmail:
                            errorMessage.text = "Please enter an email address.";
                            break;
                        case AuthError.InvalidEmail:
                            errorMessage.text = "Please enter a valid email address.";
                            break;
                        case AuthError.EmailAlreadyInUse:
                            errorMessage.text = "Email is already in use.";
                            break;
                        case AuthError.MissingPassword:
                            errorMessage.text = "Please enter a password.";
                            break;
                        case AuthError.WeakPassword:
                            errorMessage.text = "Password entered is not complex enough.";
                            break;
                        default:
                            errorMessage.text = "Unknown error signup, please try again.";
                            break;
                    }

                }
                else if (task.IsCanceled)
                {
                    errorMessage.text = "Signup cancelled";
                }
                else
                {
                    // Get the user that was created
                    var user = task.Result.User;

                    // Create a new player profile
                    var player = new Player(Email.text, Username.text, Vector3.zero);

                    // Convert the profile to JSON
                    var json = JsonUtility.ToJson(player);

                    // Save the new player profile
                    FirebaseDatabase.DefaultInstance
                        .GetReference("players")
                        .Child(user.UserId)
                        .SetRawJsonValueAsync(json);

                    StartListeningForPlayerChanges();

                    // COMPLETE: log user ID + name that was generated
                    Debug.Log($"SIGNUP: NEW User: {Username.text} - UserID: {user.UserId}");

                    MenuNavigator.Instance.ShowByName("MainMenuPage");
                    //  SceneManager.LoadScene("GameScene");
                }
            });

    }

    public void Login()
    {
        if (CheckInputs() == false) return; // Stop processing if CheckInput() is false

        FirebaseAuth.DefaultInstance
            .SignInWithEmailAndPasswordAsync(Email.text, Password.text)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted)
                {
                    Debug.Log(task.Exception);
                    errorMessage.text = task.Exception.Message;

                    var firebaseException = task.Exception.GetBaseException() as FirebaseException;
                    var authError = (AuthError)firebaseException.ErrorCode;

                    switch (authError)
                    {
                        case AuthError.MissingEmail:
                            errorMessage.text = "Please enter an email address.";
                            break;
                        case AuthError.InvalidEmail:
                            errorMessage.text = "Please enter a valid email address.";
                            break;
                        case AuthError.MissingPassword:
                            errorMessage.text = "Please enter a password.";
                            break;
                        case AuthError.WrongPassword:
                            errorMessage.text = "Wrong password. Please try again.";
                            break;
                        case AuthError.UserNotFound:
                            errorMessage.text = "User not found. Perhaps try creating a new account?";
                            break;
                        default:
                            errorMessage.text = "Unknown error signup, please try again.";
                            break;
                    }
                }
                else if (task.IsCanceled)
                {
                    errorMessage.text = "Login cancelled";
                }
                else
                {
                    // Get the user that logged in
                    var user = task.Result.User;

                    // Print loggd in user's ID
                    Debug.Log($"LOGIN: UserID - {user.UserId}");

                    StartListeningForPlayerChanges();

                    // Load the users profile
                    FirebaseDatabase.DefaultInstance
                       .GetReference("players")
                       .Child(user.UserId)
                       .GetValueAsync()
                       .ContinueWithOnMainThread(task =>
                       {
                           if (task.IsFaulted)
                           {
                               Debug.LogError(task.Exception);
                           }
                           else
                           {
                               // Check if user has a player profile in firebase
                               var snapshot = task.Result;
                               if (!snapshot.Exists)
                               {
                                   Debug.LogWarning("This user has no player profile!");
                                   return;
                               }

                               // Get the JSON of the loaded player data
                               var json = snapshot.GetRawJsonValue();

                               // Convert (deserialize) JSON to player object
                               var player = JsonUtility.FromJson<Player>(json);

                               Debug.Log($"Login complete! Welcome {player.username}");

                               MenuNavigator.Instance.ShowByName("MainMenuPage");
                           }
                       });
                }
            });
    }

    public void ForgotPassword()
    {
        errorMessage.text = "";

        if (Email.text.Length == 0)
        {
            errorMessage.text = "Please enter an email address";
            return;
        }

        FirebaseAuth.DefaultInstance
            .SendPasswordResetEmailAsync(Email.text)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted)
                {
                    Debug.LogError(task.Exception);
                    errorMessage.text = task.Exception.Message;
                }
                else if (task.IsCanceled)
                {
                    errorMessage.text = "Forgot password cancelled";
                }
                else
                {
                    errorMessage.text = "Please check your email for passord reset instructions";
                }
            });
    }

    public void SignOut()
    {
        FirebaseAuth.DefaultInstance.SignOut();

        Debug.Log("Signed out successfully!");
    }




    private void StartListeningForPlayerChanges()
    {
        StopListeningForPlayerChanges();

        playerListenerReference = GetCurrentPlayerReference();

        if (playerListenerReference == null)
        {
            return;
        }

        playerListenerReference.ValueChanged += PlayerValueChanged;
        Debug.Log("CRUD listener started.");
    }

    private void StopListeningForPlayerChanges()
    {
        if (playerListenerReference == null)
        {
            return;
        }

        playerListenerReference.ValueChanged -= PlayerValueChanged;
        playerListenerReference = null;
        Debug.Log("CRUD listener stopped.");
    }

    private void PlayerValueChanged(object sender, ValueChangedEventArgs args)
    {
        if (args.DatabaseError != null)
        {
            Debug.LogError($"CRUD listener error: {args.DatabaseError.Message}");
            return;
        }

        var snapshot = args.Snapshot;

        if (!snapshot.Exists)
        {
            Debug.Log("CRUD listener: this user's player profile was deleted.");
            return;
        }

        var json = snapshot.GetRawJsonValue();
        var player = JsonUtility.FromJson<Player>(json);

        Debug.Log($"CRUD listener: player data changed. Username: {player.username}");
    }

    private void OnDestroy()
    {
        StopListeningForPlayerChanges();
    }

    public void ReadPlayer()
    {
        // Identify UserID + cancel operations if no userID is found
        DatabaseReference playerRef = GetCurrentPlayerReference();

        if (playerRef == null)
        {
            return;
        }

        // Read the player back from the database
        playerRef
            .GetValueAsync()
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted)
                {
                    Debug.LogError(task.Exception);
                }
                else if (!task.IsCanceled)
                {
                    // Get snapshot of the data we've received
                    var snapshot = task.Result;

                    if (!snapshot.Exists)
                    {
                        Debug.LogWarning("No player profile exists for this user.");
                        return;
                    }

                    // Get JSON data back from the snapshot
                    var json = snapshot.GetRawJsonValue();

                    // Convert (deserialize) the JSON back into player object
                    var player = JsonUtility.FromJson<Player>(json);

                    Debug.Log($"CRUD: Read done (Player {player.username}: {player.email})");
                }
            });
    }

    public void UpdatePlayer()
    {
        // Identify UserID + cancel operations if no userID is found
        DatabaseReference playerRef = GetCurrentPlayerReference();

        if (playerRef == null)
        {
            return;
        }

        // Update the player's name
        playerRef
            .Child("username")
            .SetValueAsync("SteveNewName");

        Debug.Log("CRUD: Update started");
    }

    public void DeletePlayer()
    {
        // Identify UserID + cancel operations if no userID is found
        DatabaseReference playerRef = GetCurrentPlayerReference();

        if (playerRef == null)
        {
            return;
        }

        playerRef.RemoveValueAsync();

        Debug.Log("CRUD: Delete started");
    }
}

[Serializable]
public class Player
{
    public string email;
    public string username;
    public Vector3 position;

    public Player(string email, string username, Vector3 position)
    {
        this.email = email;
        this.username = username;
        this.position = position;
    }
}
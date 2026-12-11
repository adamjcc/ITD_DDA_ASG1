using System;
using Firebase;
using Firebase.Auth;
using Firebase.Extensions;
using TMPro;
using UnityEngine;

/// <summary>
/// Login page (BakeLab_UI): sign up, log in, forgot password, sign out. Firebase AUTH only;
/// the database part (the player profile) goes through DataManager.
///
/// Button wiring in BakeLab_UI (unchanged): Signup, Login, ForgotPassword, and SignOut on every Sign out button.
/// "Continue as guest" just opens the main menu: a guest is simply "not signed in"
/// (DataManager.IsSignedIn is false), so nothing is saved.
///
/// Firebase keeps the user signed in across scenes AND app launches, so MenuNavigator opens the
/// main menu straight away when someone is already signed in.
/// </summary>
public class databaseScript : MonoBehaviour
{
    public TMP_InputField Username;
    public TMP_InputField Email;
    public TMP_InputField Password;
    public TMP_Text errorMessage;

    // Same rule as the website's sign-up form: new passwords need 8+ characters.
    private const int MinPasswordLength = 8;

    // Sign-up needs a username (3-16 characters, the database rule checks the same) and an
    // 8+ character password. Login only needs SOME password, so older/shorter ones still work.
    private bool CheckInputs(bool isSignup)
    {
        errorMessage.text = "";
        string name = Username.text.Trim();
        if (isSignup && (name.Length < 3 || name.Length > 16))
        {
            errorMessage.text = "Please enter a username of 3 to 16 characters.";
            return false;
        }
        if (Email.text.Length == 0)
        {
            errorMessage.text = "Please enter an email address.";
            return false;
        }
        if (Password.text.Length == 0)
        {
            errorMessage.text = "Please enter a password.";
            return false;
        }
        if (isSignup && Password.text.Length < MinPasswordLength)
        {
            errorMessage.text = "Please use a password of at least 8 characters.";
            return false;
        }
        return true;
    }

    // Turns a Firebase error into a friendly message. Never show the raw exception to players.
    private static string FriendlyError(AggregateException exception, string fallback)
    {
        Debug.LogWarning(exception);
        if (!(exception?.GetBaseException() is FirebaseException firebaseException)) return fallback;

        switch ((AuthError)firebaseException.ErrorCode)
        {
            case AuthError.MissingEmail: return "Please enter an email address.";
            case AuthError.InvalidEmail: return "Please enter a valid email address.";
            case AuthError.MissingPassword: return "Please enter a password.";
            case AuthError.WeakPassword: return "Please use a password of at least 8 characters.";
            case AuthError.EmailAlreadyInUse: return "That email already has an account. Try logging in.";
            case AuthError.WrongPassword:
            case AuthError.UserNotFound:
            case AuthError.InvalidCredential: return "Email or password is incorrect.";
            case AuthError.TooManyRequests: return "Too many tries. Please wait a minute.";
            case AuthError.NetworkRequestFailed: return "No internet connection. Check it, or continue as guest.";
            default: return fallback;
        }
    }

    public void Signup()
    {
        if (!CheckInputs(isSignup: true)) return;
        string username = Username.text.Trim();

        FirebaseAuth.DefaultInstance
            .CreateUserWithEmailAndPasswordAsync(Email.text, Password.text)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted || task.IsCanceled)
                {
                    errorMessage.text = FriendlyError(task.Exception, "Couldn't create the account. Please try again.");
                    return;
                }

                Debug.Log($"SIGNUP: {username} ({task.Result.User.UserId})");
                DataManager.CreatePlayer(username);   // players/{uid} with a fresh profile
                MenuNavigator.Instance.ShowByName("MainMenuPage");
            });
    }

    public void Login()
    {
        if (!CheckInputs(isSignup: false)) return;

        FirebaseAuth.DefaultInstance
            .SignInWithEmailAndPasswordAsync(Email.text, Password.text)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted || task.IsCanceled)
                {
                    errorMessage.text = FriendlyError(task.Exception, "Couldn't log in. Please try again.");
                    return;
                }

                Debug.Log($"LOGIN: {task.Result.User.UserId}");
                MenuNavigator.Instance.ShowByName("MainMenuPage");
            });
    }

    public void ForgotPassword()
    {
        errorMessage.text = "";
        if (Email.text.Length == 0)
        {
            errorMessage.text = "Enter your email address first.";
            return;
        }

        FirebaseAuth.DefaultInstance
            .SendPasswordResetEmailAsync(Email.text)
            .ContinueWithOnMainThread(task =>
            {
                errorMessage.text = (task.IsFaulted || task.IsCanceled)
                    ? FriendlyError(task.Exception, "Couldn't send the reset email. Please try again.")
                    : "Check your email for a password reset link.";
            });
    }

    public void SignOut()
    {
        FirebaseAuth.DefaultInstance.SignOut();
        Debug.Log("Signed out.");
    }
}

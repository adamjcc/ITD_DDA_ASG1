using System;
using Firebase;
using Firebase.Auth;
using Firebase.Extensions;
using TMPro;
using UnityEngine;

/// <summary>
/// login page: sign up, log in, forgot password, sign out (firebase auth only, the profile goes thru DataManager)
/// continue as guest just opens the menu, a guest is just someone not signed in so nothing gets saved
/// firebase remembers the login across scenes and app launches so MenuNavigator skips straight to the menu
/// </summary>
public class databaseScript : MonoBehaviour
{
    public TMP_InputField Username;
    public TMP_InputField Email;
    public TMP_InputField Password;
    public TMP_Text errorMessage;

    // same as the websites signup, new passwords need 8+ chars
    private const int MinPasswordLength = 8;

    // signup needs a username (3-16 chars, db rules check this too) and an 8+ char password
    // login just needs some password so older shorter ones still work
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

    // turns a firebase error into a friendly message, never show players the raw exception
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

                MenuNavigator.Instance.ShowByName("MainMenuPage");
            });
    }

    public void ForgotPassword()
    {
        // firebase emails a reset link to this address, the player picks a new password on that page
        errorMessage.text = "";
        string email = Email.text.Trim();   // a stray space from the keyboard makes the email invalid
        if (email.Length == 0)
        {
            errorMessage.text = "Type your email above, then tap Forgot password.";
            return;
        }

        errorMessage.text = "Sending reset email...";
        FirebaseAuth.DefaultInstance
            .SendPasswordResetEmailAsync(email)
            .ContinueWithOnMainThread(task =>
            {
                errorMessage.text = (task.IsFaulted || task.IsCanceled)
                    ? FriendlyError(task.Exception, "Couldn't send the reset email. Please try again.")
                    : "Reset link sent to " + email + ". Check your inbox and spam folder.";
            });
    }

    public void SignOut()
    {
        FirebaseAuth.DefaultInstance.SignOut();
    }
}

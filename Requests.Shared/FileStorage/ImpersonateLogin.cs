using System.Runtime.InteropServices;
using System.Security.Principal;

namespace Requests.Shared.FileStorage
{
    internal class ImpersonateLogin : IDisposable
    {
        protected const int LOGON32_PROVIDER_DEFAULT = 0;
        protected const int LOGON32_LOGON_INTERACTIVE = 2;

        private WindowsIdentity? _identity = null;
        public WindowsIdentity Identity => _identity ?? throw new InvalidOperationException();

        private nint m_accessToken;

        [DllImport("advapi32.dll", SetLastError = true)]
        private static extern bool LogonUser(
            string lpszUsername,
            string lpszDomain,
            string lpszPassword,
            int dwLogonType,
            int dwLogonProvider,
            ref nint phToken);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        private extern static bool CloseHandle(nint handle);

        private ImpersonateLogin(string username, string domain, string password)
        {
            Login(username, domain, password);
        }

        public static ImpersonateLogin LoginAs(string username, string domain, string password)
        {
            return new ImpersonateLogin(username, domain, password);
        }

        public static ImpersonateLogin LoginAsPhotoBank()
        {
            return new ImpersonateLogin("erp_photobank", "KROST", "K3*dj#mTvs(cW");
        }

        public void Login(string username, string domain, string password)
        {
            if (_identity != null)
            {
                _identity.Dispose();
                _identity = null;
            }

            try
            {
                m_accessToken = new nint(0);
                Logout();

                m_accessToken = nint.Zero;
                bool logonSuccessfull = LogonUser(
                    username,
                    domain,
                    password,
                    LOGON32_LOGON_INTERACTIVE,
                    LOGON32_PROVIDER_DEFAULT,
                    ref m_accessToken);

                if (!logonSuccessfull)
                {
                    int error = Marshal.GetLastWin32Error();
                    throw new System.ComponentModel.Win32Exception(error);
                }

                _identity = new WindowsIdentity(m_accessToken);
            }
            catch
            {
                throw;
            }
        }

        public void Logout()
        {
            if (m_accessToken != nint.Zero)
            {
                CloseHandle(m_accessToken);
            }

            m_accessToken = nint.Zero;

            if (_identity != null)
            {
                _identity.Dispose();
                _identity = null;
            }
        }

        public void Dispose()
        {
            Logout();
        }
    }
}

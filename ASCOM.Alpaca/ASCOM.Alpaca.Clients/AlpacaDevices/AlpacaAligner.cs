using ASCOM.Common;
using ASCOM.Common.Alpaca;
using ASCOM.Common.DeviceInterfaces;
using ASCOM.Common.DeviceStateClasses;
using ASCOM.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Reflection;

namespace ASCOM.Alpaca.Clients
{
    /// <summary>
    /// ASCOM Alpaca Aligner client
    /// </summary>
    public class AlpacaAligner : AlpacaDeviceBaseClass, IAlignerV1
    {
        #region Variables and Constants

        #endregion

        #region Initialiser

        /// <summary>
        /// Create a client for an Alpaca Aligner device with all parameters set to default values
        /// </summary>
        public AlpacaAligner()
        {
            Initialise();
        }

        /// <summary>
        /// Initializes a new instance of the AlpacaAligner class using the specified configuration settings.
        /// </summary>
        /// <param name="configuration">The configuration settings used to initialize the aligner. Cannot be null.</param>
        public AlpacaAligner(AlpacaConfiguration configuration)
        {
            this.serviceType = configuration.ServiceType;
            this.ipAddressString = configuration.IpAddressString;
            this.portNumber = configuration.PortNumber;
            this.remoteDeviceNumber = configuration.RemoteDeviceNumber;
            this.establishConnectionTimeout = configuration.EstablishConnectionTimeout;
            this.standardDeviceResponseTimeout = configuration.StandardDeviceResponseTimeout;
            this.longDeviceResponseTimeout = configuration.LongDeviceResponseTimeout;
            this.clientNumber = configuration.ClientNumber;
            this.userName = configuration.UserName;
            this.password = configuration.Password;
            this.strictCasing = configuration.StrictCasing;
            this.logger = configuration.Logger;
            this.userAgentProductName = configuration.UserAgentProductName;
            this.userAgentProductVersion = configuration.UserAgentProductVersion;
            this.trustUserGeneratedSslCertificates = configuration.TrustUserGeneratedSslCertificates;
            this.request100Continue = configuration.Request100Continue;
            this.numberOfRetries = configuration.NumberOfRetries;
            this.uniqueId = configuration.UniqueId;

            Initialise();
        }

        /// <summary>
        /// Create an Alpaca SafetyMonitor device specifying all parameters
        /// </summary>
        /// <param name="serviceType">HTTP or HTTPS</param>
        /// <param name="ipAddressString">Alpaca device's IP Address</param>
        /// <param name="portNumber">Alpaca device's IP Port number</param>
        /// <param name="remoteDeviceNumber">Alpaca device's device number e.g. Telescope/0</param>
        /// <param name="establishConnectionTimeout">Timeout (seconds) to initially connect to the Alpaca device</param>
        /// <param name="standardDeviceResponseTimeout">Timeout (seconds) for transactions that are expected to complete quickly e.g. retrieving CanXXX properties</param>
        /// <param name="longDeviceResponseTimeout">Timeout (seconds) for transactions that are expected to take a long time to complete e.g. Camera.ImageArray</param>
        /// <param name="clientNumber">Arbitrary integer that represents this client. (Should be the same for all transactions from this client)</param>
        /// <param name="userName">Basic authentication user name for the Alpaca device</param>
        /// <param name="password">basic authentication password for the Alpaca device</param>
        /// <param name="strictCasing">Tolerate or throw exceptions  if the Alpaca device does not use strictly correct casing for JSON object element names.</param>
        /// <param name="logger">Optional ILogger instance that can be sued to record operational information during execution</param>
        /// <param name="userAgentProductName">Optional product name to include in the User-Agent HTTP header sent to the Alpaca device</param>
        /// <param name="userAgentProductVersion">Optional product version to include in the User-Agent HTTP header sent to the Alpaca device</param>
        /// <param name="trustUserGeneratedSslCertificates">Trust user generated SSL certificates</param>
        /// <param name="request100Continue">Request 100-continue behaviour for HTTP requests. Defaults to false.</param>
        /// <param name="numberOfRetries">Number of communication retries this client will make. Defaults to 1.</param>
        /// <param name="uniqueId">Unique identifier for the Alpaca device. Defaults to an empty string.</param>
        public AlpacaAligner(ServiceType serviceType = AlpacaClient.CLIENT_SERVICETYPE_DEFAULT,
                                   string ipAddressString = AlpacaClient.CLIENT_IPADDRESS_DEFAULT,
                                   int portNumber = AlpacaClient.CLIENT_IPPORT_DEFAULT,
                                   int remoteDeviceNumber = AlpacaClient.CLIENT_REMOTEDEVICENUMBER_DEFAULT,
                                   int establishConnectionTimeout = AlpacaClient.CLIENT_ESTABLISHCONNECTIONTIMEOUT_DEFAULT,
                                   int standardDeviceResponseTimeout = AlpacaClient.CLIENT_STANDARDCONNECTIONTIMEOUT_DEFAULT,
                                   int longDeviceResponseTimeout = AlpacaClient.CLIENT_LONGCONNECTIONTIMEOUT_DEFAULT,
                                   uint clientNumber = AlpacaClient.CLIENT_CLIENTNUMBER_DEFAULT,
                                   string userName = AlpacaClient.CLIENT_USERNAME_DEFAULT,
                                   string password = AlpacaClient.CLIENT_PASSWORD_DEFAULT,
                                   bool strictCasing = AlpacaClient.CLIENT_STRICTCASING_DEFAULT,
                                   ILogger logger = AlpacaClient.CLIENT_LOGGER_DEFAULT,
                                   string userAgentProductName = null,
                                   string userAgentProductVersion = null,
                                   bool trustUserGeneratedSslCertificates = AlpacaClient.TRUST_USER_GENERATED_SSL_CERTIFICATES_DEFAULT,
                                   bool request100Continue = AlpacaClient.CLIENT_REQUEST_100_CONTINUE_DEFAULT,
                                   int numberOfRetries = AlpacaClient.NUMBER_OF_RETRIES_DEFAULT,
                                   string uniqueId = AlpacaClient.UNIQUEIDENTIFIER_DEFAULT
            )
        {
            this.serviceType = serviceType;
            this.ipAddressString = ipAddressString;
            this.portNumber = portNumber;
            this.remoteDeviceNumber = remoteDeviceNumber;
            this.establishConnectionTimeout = establishConnectionTimeout;
            this.standardDeviceResponseTimeout = standardDeviceResponseTimeout;
            this.longDeviceResponseTimeout = longDeviceResponseTimeout;
            this.clientNumber = clientNumber;
            this.userName = userName;
            this.password = password;
            this.strictCasing = strictCasing;
            this.logger = logger;
            this.userAgentProductName = userAgentProductName;
            this.userAgentProductVersion = userAgentProductVersion;
            this.trustUserGeneratedSslCertificates = trustUserGeneratedSslCertificates;
            this.request100Continue = request100Continue;
            this.numberOfRetries = numberOfRetries;
            this.uniqueId = uniqueId;

            Initialise();
        }

        /// <summary>
        /// Create a client for an Alpaca SafetyMonitor device specifying the minimum number of parameters
        /// </summary>
        /// <param name="serviceType">HTTP or HTTPS</param>
        /// <param name="ipAddressString">Alpaca device's IP Address</param>
        /// <param name="portNumber">Alpaca device's IP Port number</param>
        /// <param name="remoteDeviceNumber">Alpaca device's device number e.g. Telescope/0</param>
        /// <param name="strictCasing">Tolerate or throw exceptions  if the Alpaca device does not use strictly correct casing for JSON object element names.</param>
        /// <param name="logger">Optional ILogger instance that can be sued to record operational information during execution</param>
        public AlpacaAligner(ServiceType serviceType,
                         string ipAddressString,
                         int portNumber,
                         int remoteDeviceNumber,
                         bool strictCasing,
                         ILogger logger)
        {
            this.serviceType = serviceType;
            this.ipAddressString = ipAddressString;
            this.portNumber = portNumber;
            this.remoteDeviceNumber = remoteDeviceNumber;
            this.strictCasing = strictCasing;
            base.logger = logger;
            clientNumber = RemoteDevice.GetUniqueClientNumber();
            Initialise();
        }

        private void Initialise()
        {
            try
            {
                // Set the device type
                clientDeviceType = DeviceTypes.Aligner;

                uriBase = $"{AlpacaConstants.API_URL_BASE}{AlpacaConstants.API_VERSION_V1}/{clientDeviceType}/{remoteDeviceNumber}/";


                // List parameter values
                LogMessage(logger, clientNumber, Devices.DeviceTypeToString(clientDeviceType), $"Service type: {serviceType}");
                LogMessage(logger, clientNumber, Devices.DeviceTypeToString(clientDeviceType), $"IP address: {ipAddressString}");
                LogMessage(logger, clientNumber, Devices.DeviceTypeToString(clientDeviceType), $"IP port: {portNumber}");
                LogMessage(logger, clientNumber, Devices.DeviceTypeToString(clientDeviceType), $"Remote device number: {remoteDeviceNumber}");
                LogMessage(logger, clientNumber, Devices.DeviceTypeToString(clientDeviceType), $"Establish communications timeout: {establishConnectionTimeout}");
                LogMessage(logger, clientNumber, Devices.DeviceTypeToString(clientDeviceType), $"Standard device response timeout: {standardDeviceResponseTimeout}");
                LogMessage(logger, clientNumber, Devices.DeviceTypeToString(clientDeviceType), $"Long device response timeout: {longDeviceResponseTimeout}");
                LogMessage(logger, clientNumber, Devices.DeviceTypeToString(clientDeviceType), $"Client number: {clientNumber}");
                LogMessage(logger, clientNumber, Devices.DeviceTypeToString(clientDeviceType), $"User name is Null or Empty: {string.IsNullOrEmpty(userName)}, User name is Null or White Space: {string.IsNullOrWhiteSpace(userName)}");
                LogMessage(logger, clientNumber, Devices.DeviceTypeToString(clientDeviceType), $"User name length: {password.Length}");
                LogMessage(logger, clientNumber, Devices.DeviceTypeToString(clientDeviceType), $"Password is Null or Empty: {string.IsNullOrEmpty(password)}, Password is Null or White Space: {string.IsNullOrWhiteSpace(password)}");
                LogMessage(logger, clientNumber, Devices.DeviceTypeToString(clientDeviceType), $"Password length: {password.Length}");
                LogMessage(logger, clientNumber, Devices.DeviceTypeToString(clientDeviceType), $"Strict casing: {strictCasing}");
                LogMessage(logger, clientNumber, Devices.DeviceTypeToString(clientDeviceType), $"Trust user generated SSL certificates: {trustUserGeneratedSslCertificates}");
                LogMessage(logger, clientNumber, Devices.DeviceTypeToString(clientDeviceType), $"Request 100CONTINUE: {request100Continue}");
                LogMessage(logger, clientNumber, Devices.DeviceTypeToString(clientDeviceType), $"Number of retries: {numberOfRetries}");
                LogMessage(logger, clientNumber, Devices.DeviceTypeToString(clientDeviceType), $"Unique ID: {uniqueId}");

                RemoteDevice.CreateHttpClient(ref client, serviceType, ipAddressString, portNumber, clientNumber, clientDeviceType, userName, password, ImageArrayCompression.None,
                    logger, userAgentProductName, userAgentProductVersion, trustUserGeneratedSslCertificates, request100Continue, uniqueId);
                LogMessage(logger, clientNumber, Devices.DeviceTypeToString(clientDeviceType), "Completed initialisation");
            }
            catch (Exception ex)
            {
                LogMessage(logger, clientNumber, Devices.DeviceTypeToString(clientDeviceType), ex.ToString());
            }
        }

        public void FindHome()
        {
            RemoteDevice.CallNoParameters(CreateParameters(longDeviceResponseTimeout, "FindHome", MemberTypes.Method));
        }

        public void Halt()
        {
            RemoteDevice.CallNoParameters(CreateParameters(longDeviceResponseTimeout, "Halt", MemberTypes.Method));
        }

        public void Move(double X, double Y, double Z)
        {
            Dictionary<string, string> Parameters = new Dictionary<string, string>
            {
                { AlpacaConstants.X_PARAMETER_NAME, X.ToString(CultureInfo.InvariantCulture) },
                { AlpacaConstants.Y_PARAMETER_NAME, Y.ToString(CultureInfo.InvariantCulture) },
                { AlpacaConstants.Z_PARAMETER_NAME, Z.ToString(CultureInfo.InvariantCulture) }
            };
            RemoteDevice.Send<NoReturnValue>(CreateParameters(longDeviceResponseTimeout, "Move", MemberTypes.Method), Parameters, HttpMethod.Put);
        }

        public void MoveAbsolute(double X, double Y, double Z)
        {
            Dictionary<string, string> Parameters = new Dictionary<string, string>
            {
                { AlpacaConstants.X_PARAMETER_NAME, X.ToString(CultureInfo.InvariantCulture) },
                { AlpacaConstants.Y_PARAMETER_NAME, Y.ToString(CultureInfo.InvariantCulture) },
                { AlpacaConstants.Z_PARAMETER_NAME, Z.ToString(CultureInfo.InvariantCulture) }
            };
            RemoteDevice.Send<NoReturnValue>(CreateParameters(longDeviceResponseTimeout, "MoveAbsolute", MemberTypes.Method), Parameters, HttpMethod.Put);
        }

        public void Sync(double X, double Y, double Z)
        {
            Dictionary<string, string> Parameters = new Dictionary<string, string>
            {
                { AlpacaConstants.X_PARAMETER_NAME, X.ToString(CultureInfo.InvariantCulture) },
                { AlpacaConstants.Y_PARAMETER_NAME, Y.ToString(CultureInfo.InvariantCulture) },
                { AlpacaConstants.Z_PARAMETER_NAME, Z.ToString(CultureInfo.InvariantCulture) }
            };
            RemoteDevice.Send<NoReturnValue>(CreateParameters(longDeviceResponseTimeout, "Sync", MemberTypes.Method), Parameters, HttpMethod.Put);
        }

        #endregion

        #region Convenience members

        /// <summary>
        /// SafetyMonitor device state
        /// </summary>
        public AlignerState AlignerState
        {
            get
            {
                // Create a state object to return.
                AlignerState alignerState = new AlignerState(DeviceState, logger);
                logger?.LogMessage(LogLevel.Debug, nameof(AlignerState), $"Returning: " +
                    $"IsMoving: '{alignerState.IsMoving}', " +
                    $"XPosition: '{alignerState.XPosition}', " +
                    $"YPosition: '{alignerState.YPosition}', " +
                    $"ZPosition: '{alignerState.ZPosition}', " +
                    $"Time stamp: '{alignerState.TimeStamp}'");

                // Return the device specific state class
                return alignerState;
            }
        }

        #endregion

        #region IAlignerV1 Implementation

        /// <inheritdoc/>
        public IAlignerConfigurationV1 Configuration
        {
            get
            {
                IAlignerConfigurationV1 configuration = null;

                switch (InterfaceVersion)
                {
                    case 1:
                        configuration = RemoteDevice.GetValue<IAlignerConfigurationV1>(CreateParameters(standardDeviceResponseTimeout, "Configuration", MemberTypes.Property));
                        break;

                    default:
                        throw new InvalidValueException($"AlpacaAligner.Configuration - Unsupported Aligner interface version: {InterfaceVersion}. Supported values: v1 only.");
                }

                logger?.LogMessage(LogLevel.Debug, nameof(Configuration), string.Join(", ",
                        typeof(IAlignerConfigurationV1)
                            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                            .Select(property =>
                            {
                                try
                                {
                                    return $"{property.Name} : {property.GetValue(configuration) ?? "Not implemented"}";
                                }
                                catch (TargetInvocationException ex)
                                {
                                    return $"{property.Name} : {ex.InnerException.Message ?? ex.Message}";
                                }
                            })));

                return configuration;
            }
        }

        /// <inheritdoc/>
        public bool IsMoving
        {
            get
            {
                return RemoteDevice.GetValue<bool>(CreateParameters(standardDeviceResponseTimeout, "IsMoving", MemberTypes.Property));
            }
        }

        /// <inheritdoc/>
        public double XPosition
        {
            get
            {
                return RemoteDevice.GetValue<double>(CreateParameters(standardDeviceResponseTimeout, "XPosition", MemberTypes.Property));
            }
        }

        /// <inheritdoc/>
        public double YPosition
        {
            get
            {
                return RemoteDevice.GetValue<double>(CreateParameters(standardDeviceResponseTimeout, "YPosition", MemberTypes.Property));
            }
        }

        /// <inheritdoc/>
        public double ZPosition
        {
            get
            {
                return RemoteDevice.GetValue<double>(CreateParameters(standardDeviceResponseTimeout, "ZPosition", MemberTypes.Property));
            }
        }

        #endregion

    }
}
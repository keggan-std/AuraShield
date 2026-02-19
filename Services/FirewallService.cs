using System;
using System.Linq;
using WindowsFirewallHelper;
using WindowsFirewallHelper.FirewallRules;

namespace AuraShield.Services
{
    public class FirewallService
    {
        private const string FirewallRulePrefix = "AuraShield_";

        /// <summary>
        /// Adds or updates an application firewall rule to block/allow network access.
        /// </summary>
        /// <param name="appPath">The full path to the application executable.</param>
        /// <param name="allow">True to allow, false to block.</param>
        /// <param name="direction">Inbound or Outbound.</param>
        /// <returns>True if successful, false otherwise.</returns>
        public bool AddOrUpdateApplicationRule(string appPath, bool allow, FirewallDirection direction)
        {
            string ruleName = $"{FirewallRulePrefix}App_{Guid.NewGuid():N}"; // Unique rule name

            try
            {
                // Remove existing rules for this app path to avoid duplicates if updating
                var existingRules = FirewallManager.Instance.Rules
                    .Where(r => r.ApplicationName != null && 
                                r.ApplicationName.Equals(appPath, StringComparison.OrdinalIgnoreCase) &&
                                r.Name.StartsWith(FirewallRulePrefix))
                    .ToList();
                
                foreach (var rule in existingRules)
                {
                    FirewallManager.Instance.Rules.Remove(rule);
                }

                var action = allow ? FirewallAction.Allow : FirewallAction.Block;

                var newRule = FirewallManager.Instance.CreateApplicationRule(
                    ruleName,
                    action,
                    appPath
                );
                newRule.Direction = direction;
                newRule.IsEnable = true;

                FirewallManager.Instance.Rules.Add(newRule);
                System.Diagnostics.Debug.WriteLine($"{(allow ? "Allowed" : "Blocked")} {appPath} ({direction}) via firewall rule '{newRule.Name}'.");
                return true;
            }
            catch (UnauthorizedAccessException ex)
            {
                System.Diagnostics.Debug.WriteLine($"Firewall access denied. Run as administrator. Error: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error adding/updating application firewall rule for {appPath}: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Removes an application firewall rule based on the application path.
        /// </summary>
        /// <param name="appPath">The full path to the application executable.</param>
        /// <returns>True if successful, false otherwise.</returns>
        public bool RemoveApplicationRule(string appPath)
        {
            try
            {
                var rulesToRemove = FirewallManager.Instance.Rules
                    .Where(r => r.ApplicationName != null &&
                                r.ApplicationName.Equals(appPath, StringComparison.OrdinalIgnoreCase) && 
                                r.Name.StartsWith(FirewallRulePrefix))
                    .ToList(); // ToList to avoid modifying collection during iteration

                if (!rulesToRemove.Any())
                {
                    System.Diagnostics.Debug.WriteLine($"No AuraShield application firewall rules found for {appPath}.");
                    return true; // Consider it successful if no rules to remove
                }

                foreach (var rule in rulesToRemove)
                {
                    FirewallManager.Instance.Rules.Remove(rule);
                    System.Diagnostics.Debug.WriteLine($"Removed application firewall rule '{rule.Name}'.");
                }
                return true;
            }
            catch (UnauthorizedAccessException ex)
            {
                System.Diagnostics.Debug.WriteLine($"Firewall access denied. Run as administrator. Error: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error removing application firewall rule for {appPath}: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Checks if an application is currently blocked by an AuraShield firewall rule.
        /// </summary>
        /// <param name="appPath">The full path to the application executable.</param>
        /// <returns>True if blocked, false otherwise.</returns>
        public bool IsApplicationBlocked(string appPath)
        {
            try
            {
                return FirewallManager.Instance.Rules
                    .Any(r => r.ApplicationName != null &&
                              r.ApplicationName.Equals(appPath, StringComparison.OrdinalIgnoreCase) &&
                              r.Name.StartsWith(FirewallRulePrefix) &&
                              r.Action == FirewallAction.Block &&
                              r.IsEnable);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error checking application firewall status for {appPath}: {ex.Message}");
                return false; // Assume not blocked on error
            }
        }

        // --- Service-specific Firewall Rules (using COM API via dynamic) ---
        // Using dynamic objects to work with Windows Firewall COM API without direct type references.
        // COM Enums: NET_FW_RULE_DIRECTION_IN=1, NET_FW_RULE_DIRECTION_OUT=2
        // NET_FW_ACTION_BLOCK=0, NET_FW_ACTION_ALLOW=1

        /// <summary>
        /// Adds or updates a service firewall rule to block/allow network access.
        /// </summary>
        /// <param name="serviceName">The actual service name (e.g., "Spooler").</param>
        /// <param name="allow">True to allow, false to block.</param>
        /// <param name="direction">1 for Inbound, 2 for Outbound.</param>
        /// <returns>True if successful, false otherwise.</returns>
        public bool AddOrUpdateServiceRule(string serviceName, bool allow, int direction)
        {
            string directionSuffix = direction == 1 ? "In" : "Out";
            string ruleName = $"{FirewallRulePrefix}Service_{serviceName}_{directionSuffix}";
            try
            {
                Type policyType = Type.GetTypeFromProgID("HNetCfg.FwPolicy2");
                dynamic firewallPolicy = Activator.CreateInstance(policyType);

                // Remove existing rule with the same name
                var existingRule = GetServiceRuleByName(firewallPolicy, ruleName);
                if (existingRule != null)
                {
                    firewallPolicy.Rules.Remove(ruleName);
                }

                Type ruleType = Type.GetTypeFromProgID("HNetCfg.FWRule");
                dynamic newRule = Activator.CreateInstance(ruleType);
                newRule.Name = ruleName;
                newRule.Description = $"AuraShield rule for service '{serviceName}'";
                newRule.ServiceName = serviceName;
                newRule.Action = allow ? 1 : 0; // 1 = ALLOW, 0 = BLOCK
                newRule.Direction = direction; // 1 = IN, 2 = OUT
                newRule.Enabled = true;
                newRule.InterfaceTypes = "All"; // Apply to all interface types

                firewallPolicy.Rules.Add(newRule);
                System.Diagnostics.Debug.WriteLine($"{(allow ? "Allowed" : "Blocked")} service '{serviceName}' ({(direction == 1 ? "Inbound" : "Outbound")}) via firewall rule '{newRule.Name}'.");
                return true;
            }
            catch (UnauthorizedAccessException ex)
            {
                System.Diagnostics.Debug.WriteLine($"Firewall access denied. Run as administrator. Error: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error adding/updating service firewall rule for {serviceName}: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Removes a service firewall rule.
        /// </summary>
        /// <param name="ruleName">The name of the rule to remove.</param>
        /// <returns>True if successful, false otherwise.</returns>
        public bool RemoveServiceRule(string ruleName)
        {
            try
            {
                Type policyType = Type.GetTypeFromProgID("HNetCfg.FwPolicy2");
                dynamic firewallPolicy = Activator.CreateInstance(policyType);

                firewallPolicy.Rules.Remove(ruleName);
                System.Diagnostics.Debug.WriteLine($"Removed service firewall rule '{ruleName}'.");
                return true;
            }
            catch (System.IO.FileNotFoundException)
            {
                System.Diagnostics.Debug.WriteLine($"Service firewall rule '{ruleName}' not found.");
                return true; // Consider successful if rule doesn't exist
            }
            catch (UnauthorizedAccessException ex)
            {
                System.Diagnostics.Debug.WriteLine($"Firewall access denied. Run as administrator. Error: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error removing service firewall rule '{ruleName}': {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Removes all AuraShield firewall rules for a given service name.
        /// </summary>
        public bool RemoveAllServiceRules(string serviceName)
        {
            try
            {
                Type policyType = Type.GetTypeFromProgID("HNetCfg.FwPolicy2");
                dynamic firewallPolicy = Activator.CreateInstance(policyType);

                var ruleNamesToRemove = new System.Collections.Generic.List<string>();
                foreach (dynamic rule in firewallPolicy.Rules)
                {
                    string name = (string)rule.Name;
                    if (name.StartsWith(FirewallRulePrefix) &&
                        ((string)rule.ServiceName).Equals(serviceName, StringComparison.OrdinalIgnoreCase))
                    {
                        ruleNamesToRemove.Add(name);
                    }
                }

                foreach (string name in ruleNamesToRemove)
                {
                    firewallPolicy.Rules.Remove(name);
                    System.Diagnostics.Debug.WriteLine($"Removed service firewall rule '{name}'.");
                }
                return true;
            }
            catch (UnauthorizedAccessException ex)
            {
                System.Diagnostics.Debug.WriteLine($"Firewall access denied. Run as administrator. Error: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error removing service firewall rules for {serviceName}: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Checks if a service is currently blocked by an AuraShield firewall rule.
        /// </summary>
        /// <param name="serviceName">The actual service name.</param>
        /// <returns>True if blocked, false otherwise.</returns>
        public bool IsServiceBlocked(string serviceName)
        {
            try
            {
                Type policyType = Type.GetTypeFromProgID("HNetCfg.FwPolicy2");
                dynamic firewallPolicy = Activator.CreateInstance(policyType);

                foreach (dynamic rule in firewallPolicy.Rules)
                {
                    if (((string)rule.Name).StartsWith(FirewallRulePrefix) &&
                        ((string)rule.ServiceName).Equals(serviceName, StringComparison.OrdinalIgnoreCase) &&
                        ((int)rule.Action) == 0 && // 0 = BLOCK
                        ((bool)rule.Enabled))
                    {
                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error checking service firewall status for {serviceName}: {ex.Message}");
                return false; // Assume not blocked on error
            }
        }

        /// <summary>
        /// Helper to get a service rule by name.
        /// </summary>
        private dynamic GetServiceRuleByName(dynamic policy, string ruleName)
        {
            try
            {
                foreach (dynamic rule in policy.Rules)
                {
                    if (((string)rule.Name) == ruleName)
                    {
                        return rule;
                    }
                }
            }
            catch
            {
                // Ignore errors and return null
            }
            return null;
        }
    }
}

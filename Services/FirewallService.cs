#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using WindowsFirewallHelper;

namespace AuraShield.Services
{
    public class FirewallService
    {
        private const string FirewallRulePrefix = "AuraShield_";

        /// <summary>
        /// Adds or updates an application firewall rule to block/allow network access.
        /// </summary>
        public bool AddOrUpdateApplicationRule(string appPath, bool allow, FirewallDirection direction)
        {
            string ruleName = $"{FirewallRulePrefix}App_{Guid.NewGuid():N}";
            try
            {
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
                var newRule = FirewallManager.Instance.CreateApplicationRule(ruleName, action, appPath);
                newRule.Direction = direction;
                newRule.IsEnable = true;

                FirewallManager.Instance.Rules.Add(newRule);
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error managing application firewall rule for {appPath}: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Removes an application firewall rule based on the application path.
        /// </summary>
        public bool RemoveApplicationRule(string appPath)
        {
            try
            {
                var rulesToRemove = FirewallManager.Instance.Rules
                    .Where(r => r.ApplicationName != null &&
                                r.ApplicationName.Equals(appPath, StringComparison.OrdinalIgnoreCase) &&
                                r.Name.StartsWith(FirewallRulePrefix))
                    .ToList();

                foreach (var rule in rulesToRemove)
                {
                    FirewallManager.Instance.Rules.Remove(rule);
                }
                return true;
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
                return false;
            }
        }

        // --- Service-specific Firewall Rules (COM API via dynamic) ---
        // COM Enums: NET_FW_RULE_DIRECTION_IN=1, NET_FW_RULE_DIRECTION_OUT=2
        // NET_FW_ACTION_BLOCK=0, NET_FW_ACTION_ALLOW=1

        /// <summary>
        /// Adds or updates a service firewall rule to block/allow network access.
        /// </summary>
        public bool AddOrUpdateServiceRule(string serviceName, bool allow, int direction)
        {
            string directionSuffix = direction == 1 ? "In" : "Out";
            string ruleName = $"{FirewallRulePrefix}Service_{serviceName}_{directionSuffix}";
            try
            {
                Type? policyType = Type.GetTypeFromProgID("HNetCfg.FwPolicy2");
                if (policyType == null) return false;
                dynamic? firewallPolicy = Activator.CreateInstance(policyType);
                if (firewallPolicy == null) return false;

                // Remove existing rule with the same name
                try { firewallPolicy.Rules.Remove(ruleName); }
                catch { /* Rule doesn't exist yet, that's fine */ }

                Type? ruleType = Type.GetTypeFromProgID("HNetCfg.FWRule");
                if (ruleType == null) return false;
                dynamic? newRule = Activator.CreateInstance(ruleType);
                if (newRule == null) return false;

                newRule.Name = ruleName;
                newRule.Description = $"AuraShield rule for service '{serviceName}'";
                newRule.ServiceName = serviceName;
                newRule.Action = allow ? 1 : 0;
                newRule.Direction = direction;
                newRule.Enabled = true;
                newRule.InterfaceTypes = "All";

                firewallPolicy.Rules.Add(newRule);
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error managing service firewall rule for {serviceName}: {ex.Message}");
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
                Type? policyType = Type.GetTypeFromProgID("HNetCfg.FwPolicy2");
                if (policyType == null) return false;
                dynamic? firewallPolicy = Activator.CreateInstance(policyType);
                if (firewallPolicy == null) return false;

                var ruleNamesToRemove = new List<string>();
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
                }
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error removing service firewall rules for {serviceName}: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Batch method: scans all firewall rules once and returns the set of service names
        /// that have active AuraShield block rules. O(rules) instead of O(services * rules).
        /// </summary>
        public HashSet<string> GetAllBlockedServiceNames()
        {
            var blocked = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                Type? policyType = Type.GetTypeFromProgID("HNetCfg.FwPolicy2");
                if (policyType == null) return blocked;
                dynamic? firewallPolicy = Activator.CreateInstance(policyType);
                if (firewallPolicy == null) return blocked;

                foreach (dynamic rule in firewallPolicy.Rules)
                {
                    string name = (string)rule.Name;
                    if (name.StartsWith(FirewallRulePrefix) &&
                        ((int)rule.Action) == 0 &&
                        ((bool)rule.Enabled))
                    {
                        string serviceName = (string)rule.ServiceName;
                        if (!string.IsNullOrEmpty(serviceName))
                            blocked.Add(serviceName);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error scanning blocked services: {ex.Message}");
            }
            return blocked;
        }

        /// <summary>
        /// Returns the count of blocked services (unique service names with active block rules).
        /// </summary>
        public int GetBlockedServiceCount()
        {
            return GetAllBlockedServiceNames().Count;
        }
    }
}

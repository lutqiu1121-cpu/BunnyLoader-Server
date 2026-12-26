#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.GameContent.ItemDropRules {
public unsafe interface IItemDropRuleCondition : global::Terraria.GameContent.ItemDropRules.IProvideItemConditionDescription {
	public abstract global::System.Boolean CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info);
	public abstract global::System.Boolean CanShowItemDropInUI();
	global::System.String global::Terraria.GameContent.ItemDropRules.IProvideItemConditionDescription.GetConditionDescription() { return default!; }
}
public unsafe class Extensions {
	public static global::Terraria.GameContent.ItemDropRules.SimpleItemDropRuleCondition ToDropCondition(global::Terraria.Condition condition, global::Terraria.GameContent.ItemDropRules.ShowItemDropInUI showItemDropInUI, global::System.Boolean showConditionInUI) { return default!; }
}
public unsafe class SimpleItemDropRuleCondition : global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition, global::Terraria.GameContent.ItemDropRules.IProvideItemConditionDescription {
	public SimpleItemDropRuleCondition(global::Terraria.Localization.LocalizedText Description, global::System.Func<global::System.Boolean> Predicate, global::Terraria.GameContent.ItemDropRules.ShowItemDropInUI ShowItemDropInUI, global::System.Boolean ShowConditionInUI) { }
	public SimpleItemDropRuleCondition(global::Terraria.GameContent.ItemDropRules.SimpleItemDropRuleCondition original) { }
	global::System.String global::Terraria.GameContent.ItemDropRules.IProvideItemConditionDescription.GetConditionDescription() { return default!; }
	global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition.CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition.CanShowItemDropInUI() { return default!; }
}
public enum ShowItemDropInUI : global::System.Int32 {
	Always = 0,
	Never = 1,
	WhenConditionSatisfied = 2,
}
public unsafe class LeadingConditionRule : tml::Terraria.GameContent.ItemDropRules.LeadingConditionRule, global::Terraria.GameContent.ItemDropRules.IItemDropRule, global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule {
	public LeadingConditionRule(global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition condition) : base((tml::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition)default!) { }
	public global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition get_condition() { return default!; }
	protected internal new virtual global::System.IntPtr Prototype { get { return default!; } }
	public new virtual global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt> ChainedRules { get { return default!; } set { } }
	public new virtual global::System.Boolean CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	public new virtual global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	public new virtual void ReportDroprates(global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.DropRateInfo> drops, global::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed feed) { }
	global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt> global::Terraria.GameContent.ItemDropRules.IItemDropRule.get_ChainedRules() { return default!; }
	global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRule.CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	void global::Terraria.GameContent.ItemDropRules.IItemDropRule.ReportDroprates(global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.DropRateInfo> drops, global::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed ratesInfo) { }
	global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult global::Terraria.GameContent.ItemDropRules.IItemDropRule.TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	global::System.Boolean global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule.get_UsesNativeImplementation() { return default!; }
	global::System.IntPtr global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule.get_Prototype() { return default!; }
}
public unsafe interface IItemDropRule {
	public abstract global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt> get_ChainedRules();
	public abstract global::System.Boolean CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info);
	public abstract void ReportDroprates(global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.DropRateInfo> drops, global::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed ratesInfo);
	public abstract global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info);
}
public unsafe struct DropAttemptInfo {
	private readonly tml::Terraria.GameContent.ItemDropRules.DropAttemptInfo __v;
	internal tml::Terraria.GameContent.ItemDropRules.DropAttemptInfo __Tml => __v;
	public DropAttemptInfo(tml::Terraria.GameContent.ItemDropRules.DropAttemptInfo v) { this.__v = v; }
	public global::Terraria.NPC npc;
	public global::System.Int32 item;
	public global::Terraria.Player player;
	public global::Terraria.Utilities.UnifiedRandom rng;
	public global::System.Boolean IsInSimulation;
	public global::System.Boolean IsExpertMode;
	public global::System.Boolean IsMasterMode;
}
public unsafe class ItemDropRule {
	public new static global::Terraria.GameContent.ItemDropRules.IItemDropRule Common(global::System.Int32 itemId, global::System.Int32 chanceDenominator, global::System.Int32 minimumDropped, global::System.Int32 maximumDropped) { return default!; }
	public new static global::Terraria.GameContent.ItemDropRules.IItemDropRule NotScalingWithLuck(global::System.Int32 itemId, global::System.Int32 chanceDenominator, global::System.Int32 minimumDropped, global::System.Int32 maximumDropped) { return default!; }
	public static global::Terraria.GameContent.ItemDropRules.IItemDropRule ByCondition(global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition condition, global::System.Int32 itemId, global::System.Int32 chanceDenominator, global::System.Int32 minimumDropped, global::System.Int32 maximumDropped, global::System.Int32 chanceNumerator) { return default!; }
	public new static global::Terraria.GameContent.ItemDropRules.IItemDropRule BossBag(global::System.Int32 itemId) { return default!; }
	public static global::Terraria.GameContent.ItemDropRules.IItemDropRule BossBagByCondition(global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition condition, global::System.Int32 itemId) { return default!; }
	public new static global::Terraria.GameContent.ItemDropRules.IItemDropRule ExpertGetsRerolls(global::System.Int32 itemId, global::System.Int32 chanceDenominator, global::System.Int32 expertRerolls) { return default!; }
	public new static global::Terraria.GameContent.ItemDropRules.IItemDropRule NormalvsExpert(global::System.Int32 itemId, global::System.Int32 chanceDenominatorInNormal, global::System.Int32 chanceDenominatorInExpert) { return default!; }
	public new static global::Terraria.GameContent.ItemDropRules.IItemDropRule OneFromOptions(global::System.Int32 chanceDenominator, global::System.Int32[] options) { return default!; }
	public new static global::Terraria.GameContent.ItemDropRules.IItemDropRule OneFromOptionsNotScalingWithLuck(global::System.Int32 chanceDenominator, global::System.Int32[] options) { return default!; }
	public static global::Terraria.GameContent.ItemDropRules.IItemDropRule SequentialRulesNotScalingWithLuck(global::System.Int32 chanceDenominator, global::Terraria.GameContent.ItemDropRules.IItemDropRule[] rules) { return default!; }
	public new static global::Terraria.GameContent.ItemDropRules.IItemDropRule CoinsBasedOnNPCValue(global::System.Int32 npcId) { return default!; }
}
public unsafe class DropBasedOnExpertMode : tml::Terraria.GameContent.ItemDropRules.DropBasedOnExpertMode, global::Terraria.GameContent.ItemDropRules.IItemDropRule, global::Terraria.GameContent.ItemDropRules.INestedItemDropRule, global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule {
	public DropBasedOnExpertMode(global::BunnyLoader.Interop.DropRules.IItemDropRule normal, global::BunnyLoader.Interop.DropRules.IItemDropRule expert) : base((tml::Terraria.GameContent.ItemDropRules.IItemDropRule)default!, (tml::Terraria.GameContent.ItemDropRules.IItemDropRule)default!) { }
	public DropBasedOnExpertMode(global::Terraria.GameContent.ItemDropRules.IItemDropRule normal, global::BunnyLoader.Interop.DropRules.IItemDropRule expert) : base((tml::Terraria.GameContent.ItemDropRules.IItemDropRule)default!, (tml::Terraria.GameContent.ItemDropRules.IItemDropRule)default!) { }
	public DropBasedOnExpertMode(global::BunnyLoader.Interop.DropRules.IItemDropRule normal, global::Terraria.GameContent.ItemDropRules.IItemDropRule expert) : base((tml::Terraria.GameContent.ItemDropRules.IItemDropRule)default!, (tml::Terraria.GameContent.ItemDropRules.IItemDropRule)default!) { }
	public DropBasedOnExpertMode(global::Terraria.GameContent.ItemDropRules.IItemDropRule ruleForNormalMode, global::Terraria.GameContent.ItemDropRules.IItemDropRule ruleForExpertMode) : base((tml::Terraria.GameContent.ItemDropRules.IItemDropRule)default!, (tml::Terraria.GameContent.ItemDropRules.IItemDropRule)default!) { }
	public global::Terraria.GameContent.ItemDropRules.IItemDropRule get_ruleForNormalMode() { return default!; }
	public global::Terraria.GameContent.ItemDropRules.IItemDropRule get_ruleForExpertMode() { return default!; }
	protected internal new virtual global::System.IntPtr Prototype { get { return default!; } }
	public new virtual global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt> ChainedRules { get { return default!; } set { } }
	public new virtual global::System.Boolean CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	public new virtual global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	public new virtual void ReportDroprates(global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.DropRateInfo> drops, global::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed feed) { }
	global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt> global::Terraria.GameContent.ItemDropRules.IItemDropRule.get_ChainedRules() { return default!; }
	global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRule.CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	void global::Terraria.GameContent.ItemDropRules.IItemDropRule.ReportDroprates(global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.DropRateInfo> drops, global::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed ratesInfo) { }
	global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult global::Terraria.GameContent.ItemDropRules.IItemDropRule.TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult global::Terraria.GameContent.ItemDropRules.INestedItemDropRule.TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info, global::Terraria.GameContent.ItemDropRules.ItemDropRuleResolveAction resolveAction) { return default!; }
	global::System.Boolean global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule.get_UsesNativeImplementation() { return default!; }
	global::System.IntPtr global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule.get_Prototype() { return default!; }
}
public unsafe class OneFromOptionsDropRule : tml::Terraria.GameContent.ItemDropRules.OneFromOptionsDropRule, global::Terraria.GameContent.ItemDropRules.IItemDropRule, global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule {
	public OneFromOptionsDropRule(global::System.Int32 chanceDenominator, global::System.Int32 chanceNumerator, global::System.Int32[] options) : base((global::System.Int32)chanceDenominator, (global::System.Int32)chanceNumerator, (global::System.Int32[])options) { }
	public global::System.Int32[] get_dropIds() { return default!; }
	protected internal new virtual global::System.IntPtr Prototype { get { return default!; } }
	public new virtual global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt> ChainedRules { get { return default!; } set { } }
	public new virtual global::System.Boolean CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	public new virtual global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	public new virtual void ReportDroprates(global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.DropRateInfo> drops, global::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed feed) { }
	global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt> global::Terraria.GameContent.ItemDropRules.IItemDropRule.get_ChainedRules() { return default!; }
	global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRule.CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	void global::Terraria.GameContent.ItemDropRules.IItemDropRule.ReportDroprates(global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.DropRateInfo> drops, global::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed ratesInfo) { }
	global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult global::Terraria.GameContent.ItemDropRules.IItemDropRule.TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	global::System.Boolean global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule.get_UsesNativeImplementation() { return default!; }
	global::System.IntPtr global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule.get_Prototype() { return default!; }
}
public unsafe class OneFromRulesRule : tml::Terraria.GameContent.ItemDropRules.OneFromRulesRule, global::Terraria.GameContent.ItemDropRules.IItemDropRule, global::Terraria.GameContent.ItemDropRules.INestedItemDropRule, global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule {
	public OneFromRulesRule(global::System.Int32 denominator) : base((global::System.Int32)denominator, (tml::Terraria.GameContent.ItemDropRules.IItemDropRule[])default!) { }
	public OneFromRulesRule(global::System.Int32 denominator, global::System.Int32 numerator) : base((global::System.Int32)denominator, (tml::Terraria.GameContent.ItemDropRules.IItemDropRule[])default!) { }
	public OneFromRulesRule(global::System.Int32 denominator, global::BunnyLoader.Interop.DropRules.IItemDropRule[] rules) : base((global::System.Int32)denominator, (tml::Terraria.GameContent.ItemDropRules.IItemDropRule[])default!) { }
	public OneFromRulesRule(global::System.Int32 denominator, global::System.Int32 numerator, global::BunnyLoader.Interop.DropRules.IItemDropRule[] rules) : base((global::System.Int32)denominator, (tml::Terraria.GameContent.ItemDropRules.IItemDropRule[])default!) { }
	public OneFromRulesRule(global::System.Int32 chanceDenominator, global::Terraria.GameContent.ItemDropRules.IItemDropRule[] options) : base((global::System.Int32)chanceDenominator, (tml::Terraria.GameContent.ItemDropRules.IItemDropRule[])default!) { }
	public OneFromRulesRule(global::System.Int32 chanceDenominator, global::System.Int32 chanceNumerator, global::Terraria.GameContent.ItemDropRules.IItemDropRule[] options) : base((global::System.Int32)chanceDenominator, (tml::Terraria.GameContent.ItemDropRules.IItemDropRule[])default!) { }
	public global::Terraria.GameContent.ItemDropRules.IItemDropRule[] get_options() { return default!; }
	protected internal new virtual global::System.IntPtr Prototype { get { return default!; } }
	public new virtual global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt> ChainedRules { get { return default!; } set { } }
	public new virtual global::System.Boolean CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	public new virtual global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	public new virtual void ReportDroprates(global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.DropRateInfo> drops, global::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed feed) { }
	global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt> global::Terraria.GameContent.ItemDropRules.IItemDropRule.get_ChainedRules() { return default!; }
	global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRule.CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	void global::Terraria.GameContent.ItemDropRules.IItemDropRule.ReportDroprates(global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.DropRateInfo> drops, global::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed ratesInfo) { }
	global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult global::Terraria.GameContent.ItemDropRules.IItemDropRule.TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult global::Terraria.GameContent.ItemDropRules.INestedItemDropRule.TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info, global::Terraria.GameContent.ItemDropRules.ItemDropRuleResolveAction resolveAction) { return default!; }
	global::System.Boolean global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule.get_UsesNativeImplementation() { return default!; }
	global::System.IntPtr global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule.get_Prototype() { return default!; }
}
public unsafe class SequentialRulesNotScalingWithLuckRule : tml::Terraria.GameContent.ItemDropRules.SequentialRulesNotScalingWithLuckRule, global::Terraria.GameContent.ItemDropRules.IItemDropRule, global::Terraria.GameContent.ItemDropRules.INestedItemDropRule {
	public global::Terraria.GameContent.ItemDropRules.IItemDropRule[] rules;
	public SequentialRulesNotScalingWithLuckRule(global::System.Int32 chanceDenominator, global::Terraria.GameContent.ItemDropRules.IItemDropRule[] rules) : base((global::System.Int32)chanceDenominator, (tml::Terraria.GameContent.ItemDropRules.IItemDropRule[])default!) { }
	public SequentialRulesNotScalingWithLuckRule(global::System.Int32 chanceDenominator, global::System.Int32 chanceNumerator, global::Terraria.GameContent.ItemDropRules.IItemDropRule[] rules) : base((global::System.Int32)chanceDenominator, (tml::Terraria.GameContent.ItemDropRules.IItemDropRule[])default!) { }
	global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt> global::Terraria.GameContent.ItemDropRules.IItemDropRule.get_ChainedRules() { return default!; }
	global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRule.CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	void global::Terraria.GameContent.ItemDropRules.IItemDropRule.ReportDroprates(global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.DropRateInfo> drops, global::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed ratesInfo) { }
	global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult global::Terraria.GameContent.ItemDropRules.IItemDropRule.TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult global::Terraria.GameContent.ItemDropRules.INestedItemDropRule.TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info, global::Terraria.GameContent.ItemDropRules.ItemDropRuleResolveAction resolveAction) { return default!; }
}
public unsafe class Chains {
	public unsafe class TryIfSucceeded : tml::Terraria.GameContent.ItemDropRules.Chains.TryIfSucceeded, global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt {
		public TryIfSucceeded(global::BunnyLoader.Interop.DropRules.IItemDropRule rule, global::System.Boolean hideLootReport) : base((tml::Terraria.GameContent.ItemDropRules.IItemDropRule)default!, (global::System.Boolean)hideLootReport) { }
		public TryIfSucceeded(global::Terraria.GameContent.ItemDropRules.IItemDropRule rule, global::System.Boolean hideLootReport) : base((tml::Terraria.GameContent.ItemDropRules.IItemDropRule)default!, (global::System.Boolean)hideLootReport) { }
		public new virtual global::Terraria.GameContent.ItemDropRules.IItemDropRule RuleToChain { get { return default!; } set { } }
		global::Terraria.GameContent.ItemDropRules.IItemDropRule global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt.get_RuleToChain() { return default!; }
		global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt.CanChainIntoRule(global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult parentResult) { return default!; }
		void global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt.ReportDroprates(global::System.Single personalDropRate, global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.DropRateInfo> drops, global::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed ratesInfo) { }
	}
	public static global::Terraria.GameContent.ItemDropRules.IItemDropRule OnSuccess(global::Terraria.GameContent.ItemDropRules.IItemDropRule rule, global::BunnyLoader.Interop.DropRules.IItemDropRule child, global::System.Boolean hideLootReport) { return default!; }
	public static global::Terraria.GameContent.ItemDropRules.IItemDropRule OnFailedRoll(global::Terraria.GameContent.ItemDropRules.IItemDropRule rule, global::BunnyLoader.Interop.DropRules.IItemDropRule child, global::System.Boolean hideLootReport) { return default!; }
	public static global::Terraria.GameContent.ItemDropRules.IItemDropRule OnFailedConditions(global::Terraria.GameContent.ItemDropRules.IItemDropRule rule, global::BunnyLoader.Interop.DropRules.IItemDropRule child, global::System.Boolean hideLootReport) { return default!; }
	public static global::Terraria.GameContent.ItemDropRules.IItemDropRule OnSuccess(global::BunnyLoader.Interop.DropRules.IItemDropRule rule, global::Terraria.GameContent.ItemDropRules.IItemDropRule child, global::System.Boolean hideLootReport) { return default!; }
	public static global::Terraria.GameContent.ItemDropRules.IItemDropRule OnFailedRoll(global::BunnyLoader.Interop.DropRules.IItemDropRule rule, global::Terraria.GameContent.ItemDropRules.IItemDropRule child, global::System.Boolean hideLootReport) { return default!; }
	public static global::Terraria.GameContent.ItemDropRules.IItemDropRule OnFailedConditions(global::BunnyLoader.Interop.DropRules.IItemDropRule rule, global::Terraria.GameContent.ItemDropRules.IItemDropRule child, global::System.Boolean hideLootReport) { return default!; }
	public static void ReportDroprates(global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt> ChainedRules, global::System.Single personalDropRate, global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.DropRateInfo> drops, global::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed ratesInfo) { }
	public static global::Terraria.GameContent.ItemDropRules.IItemDropRule OnFailedRoll(global::Terraria.GameContent.ItemDropRules.IItemDropRule rule, global::Terraria.GameContent.ItemDropRules.IItemDropRule ruleToChain, global::System.Boolean hideLootReport) { return default!; }
	public static global::Terraria.GameContent.ItemDropRules.IItemDropRule OnSuccess(global::Terraria.GameContent.ItemDropRules.IItemDropRule rule, global::Terraria.GameContent.ItemDropRules.IItemDropRule ruleToChain, global::System.Boolean hideLootReport) { return default!; }
	public static global::Terraria.GameContent.ItemDropRules.IItemDropRule OnFailedConditions(global::Terraria.GameContent.ItemDropRules.IItemDropRule rule, global::Terraria.GameContent.ItemDropRules.IItemDropRule ruleToChain, global::System.Boolean hideLootReport) { return default!; }
}
public unsafe class CommonDrop : tml::Terraria.GameContent.ItemDropRules.CommonDrop, global::Terraria.GameContent.ItemDropRules.IItemDropRule, global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule {
	public CommonDrop(global::System.IntPtr pointer, global::System.Type nativeType) : base((global::System.Int32)default!, (global::System.Int32)default!, (global::System.Int32)default!, (global::System.Int32)default!, (global::System.Int32)default!) { }
	public CommonDrop(global::BunnyLoader.Interop.GameHandle root, global::System.Type nativeType) : base((global::System.Int32)default!, (global::System.Int32)default!, (global::System.Int32)default!, (global::System.Int32)default!, (global::System.Int32)default!) { }
	public CommonDrop(global::System.Int32 itemId, global::System.Int32 chanceDenominator, global::System.Int32 amountDroppedMinimum, global::System.Int32 amountDroppedMaximum, global::System.Int32 chanceNumerator) : base((global::System.Int32)itemId, (global::System.Int32)chanceDenominator, (global::System.Int32)amountDroppedMinimum, (global::System.Int32)amountDroppedMaximum, (global::System.Int32)chanceNumerator) { }
	public ref global::System.Int32 get_itemId() { return ref __r1116559265; }
	public ref global::System.Int32 get_chanceDenominator() { return ref __r2027661484; }
	public ref global::System.Int32 get_amountDroppedMinimum() { return ref __r769430319; }
	public ref global::System.Int32 get_amountDroppedMaximum() { return ref __r2069932265; }
	public ref global::System.Int32 get_chanceNumerator() { return ref __r430120755; }
	public new virtual global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt> ChainedRules { get { return default!; } set { } }
	public virtual global::System.Boolean CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	public virtual global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	public virtual void ReportDroprates(global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.DropRateInfo> drops, global::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed ratesInfo) { }
	protected internal new virtual global::System.IntPtr Prototype { get { return default!; } }
	global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt> global::Terraria.GameContent.ItemDropRules.IItemDropRule.get_ChainedRules() { return default!; }
	global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRule.CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	void global::Terraria.GameContent.ItemDropRules.IItemDropRule.ReportDroprates(global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.DropRateInfo> drops, global::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed ratesInfo) { }
	global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult global::Terraria.GameContent.ItemDropRules.IItemDropRule.TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	global::System.Boolean global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule.get_UsesNativeImplementation() { return default!; }
	global::System.IntPtr global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule.get_Prototype() { return default!; }
	private static global::System.Int32 __r1116559265;
	private static global::System.Int32 __r2027661484;
	private static global::System.Int32 __r769430319;
	private static global::System.Int32 __r2069932265;
	private static global::System.Int32 __r430120755;
}
public unsafe class ItemDropWithConditionRule : tml::Terraria.GameContent.ItemDropRules.ItemDropWithConditionRule, global::Terraria.GameContent.ItemDropRules.IItemDropRule, global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule {
	public ItemDropWithConditionRule(global::System.Int32 itemId, global::System.Int32 chanceDenominator, global::System.Int32 amountDroppedMinimum, global::System.Int32 amountDroppedMaximum, global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition condition, global::System.Int32 chanceNumerator) : base((global::System.Int32)itemId, (global::System.Int32)chanceDenominator, (global::System.Int32)amountDroppedMinimum, (global::System.Int32)amountDroppedMaximum, (tml::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition)default!, (global::System.Int32)chanceNumerator) { }
	public global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition get_condition() { return default!; }
	protected internal new virtual global::System.IntPtr Prototype { get { return default!; } }
	public new virtual ref global::System.Int32 itemId { get { return ref __g1526599429; } }
	public new virtual ref global::System.Int32 chanceDenominator { get { return ref __g722151953; } }
	public new virtual ref global::System.Int32 amountDroppedMinimum { get { return ref __g182883675; } }
	public new virtual ref global::System.Int32 amountDroppedMaximum { get { return ref __g1659780825; } }
	public new virtual ref global::System.Int32 chanceNumerator { get { return ref __g191203122; } }
	public new virtual global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt> ChainedRules { get { return default!; } set { } }
	public new virtual global::System.Boolean CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	public new virtual global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	public new virtual void ReportDroprates(global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.DropRateInfo> drops, global::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed ratesInfo) { }
	global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt> global::Terraria.GameContent.ItemDropRules.IItemDropRule.get_ChainedRules() { return default!; }
	global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRule.CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	void global::Terraria.GameContent.ItemDropRules.IItemDropRule.ReportDroprates(global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.DropRateInfo> drops, global::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed ratesInfo) { }
	global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult global::Terraria.GameContent.ItemDropRules.IItemDropRule.TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	global::System.Boolean global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule.get_UsesNativeImplementation() { return default!; }
	global::System.IntPtr global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule.get_Prototype() { return default!; }
	private static global::System.Int32 __g1526599429;
	private static global::System.Int32 __g722151953;
	private static global::System.Int32 __g182883675;
	private static global::System.Int32 __g1659780825;
	private static global::System.Int32 __g191203122;
}
public unsafe class DropBasedOnMasterMode : tml::Terraria.GameContent.ItemDropRules.DropBasedOnMasterMode, global::Terraria.GameContent.ItemDropRules.IItemDropRule, global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule {
	public DropBasedOnMasterMode(global::Terraria.GameContent.ItemDropRules.IItemDropRule ruleForDefault, global::Terraria.GameContent.ItemDropRules.IItemDropRule ruleForMasterMode) : base((tml::Terraria.GameContent.ItemDropRules.IItemDropRule)default!, (tml::Terraria.GameContent.ItemDropRules.IItemDropRule)default!) { }
	public global::Terraria.GameContent.ItemDropRules.IItemDropRule get_ruleForDefault() { return default!; }
	public global::Terraria.GameContent.ItemDropRules.IItemDropRule get_ruleForMasterMode() { return default!; }
	protected internal new virtual global::System.IntPtr Prototype { get { return default!; } }
	public new virtual global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt> ChainedRules { get { return default!; } set { } }
	public new virtual global::System.Boolean CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	public new virtual global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	public new virtual void ReportDroprates(global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.DropRateInfo> drops, global::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed feed) { }
	global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt> global::Terraria.GameContent.ItemDropRules.IItemDropRule.get_ChainedRules() { return default!; }
	global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRule.CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	void global::Terraria.GameContent.ItemDropRules.IItemDropRule.ReportDroprates(global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.DropRateInfo> drops, global::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed ratesInfo) { }
	global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult global::Terraria.GameContent.ItemDropRules.IItemDropRule.TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	global::System.Boolean global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule.get_UsesNativeImplementation() { return default!; }
	global::System.IntPtr global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule.get_Prototype() { return default!; }
}
public unsafe class Conditions {
	public unsafe class NotExpert : tml::Terraria.GameContent.ItemDropRules.Conditions.NotExpert, global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition, global::Terraria.GameContent.ItemDropRules.IProvideItemConditionDescription {
		public NotExpert() : base() { }
		protected internal new virtual global::System.IntPtr Prototype { get { return default!; } }
		public new virtual global::System.Boolean CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
		public new virtual global::System.Boolean CanShowItemDropInUI() { return default!; }
		public new virtual global::System.String GetConditionDescription() { return default!; }
		global::System.String global::Terraria.GameContent.ItemDropRules.IProvideItemConditionDescription.GetConditionDescription() { return default!; }
		global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition.CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
		global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition.CanShowItemDropInUI() { return default!; }
	}
	public unsafe class IsExpert : tml::Terraria.GameContent.ItemDropRules.Conditions.IsExpert, global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition, global::Terraria.GameContent.ItemDropRules.IProvideItemConditionDescription {
		public IsExpert() : base() { }
		protected internal new virtual global::System.IntPtr Prototype { get { return default!; } }
		public new virtual global::System.Boolean CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
		public new virtual global::System.Boolean CanShowItemDropInUI() { return default!; }
		public new virtual global::System.String GetConditionDescription() { return default!; }
		global::System.String global::Terraria.GameContent.ItemDropRules.IProvideItemConditionDescription.GetConditionDescription() { return default!; }
		global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition.CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
		global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition.CanShowItemDropInUI() { return default!; }
	}
	public unsafe class NotFromStatue : tml::Terraria.GameContent.ItemDropRules.Conditions.NotFromStatue, global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition, global::Terraria.GameContent.ItemDropRules.IProvideItemConditionDescription {
		public NotFromStatue() : base() { }
		protected internal new virtual global::System.IntPtr Prototype { get { return default!; } }
		public new virtual global::System.Boolean CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
		public new virtual global::System.Boolean CanShowItemDropInUI() { return default!; }
		public new virtual global::System.String GetConditionDescription() { return default!; }
		global::System.String global::Terraria.GameContent.ItemDropRules.IProvideItemConditionDescription.GetConditionDescription() { return default!; }
		global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition.CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
		global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition.CanShowItemDropInUI() { return default!; }
	}
	public unsafe class NotRemixSeed : tml::Terraria.GameContent.ItemDropRules.Conditions.NotRemixSeed, global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition, global::Terraria.GameContent.ItemDropRules.IProvideItemConditionDescription {
		public NotRemixSeed() : base() { }
		protected internal new virtual global::System.IntPtr Prototype { get { return default!; } }
		public new virtual global::System.Boolean CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
		public new virtual global::System.Boolean CanShowItemDropInUI() { return default!; }
		public new virtual global::System.String GetConditionDescription() { return default!; }
		global::System.String global::Terraria.GameContent.ItemDropRules.IProvideItemConditionDescription.GetConditionDescription() { return default!; }
		global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition.CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
		global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition.CanShowItemDropInUI() { return default!; }
	}
	public unsafe class DownedAllMechBosses : tml::Terraria.GameContent.ItemDropRules.Conditions.DownedAllMechBosses, global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition, global::Terraria.GameContent.ItemDropRules.IProvideItemConditionDescription {
		public DownedAllMechBosses() : base() { }
		protected internal new virtual global::System.IntPtr Prototype { get { return default!; } }
		public new virtual global::System.Boolean CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
		public new virtual global::System.Boolean CanShowItemDropInUI() { return default!; }
		public new virtual global::System.String GetConditionDescription() { return default!; }
		global::System.String global::Terraria.GameContent.ItemDropRules.IProvideItemConditionDescription.GetConditionDescription() { return default!; }
		global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition.CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
		global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition.CanShowItemDropInUI() { return default!; }
	}
	public unsafe class DownedPlantera : tml::Terraria.GameContent.ItemDropRules.Conditions.DownedPlantera, global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition, global::Terraria.GameContent.ItemDropRules.IProvideItemConditionDescription {
		public DownedPlantera() : base() { }
		protected internal new virtual global::System.IntPtr Prototype { get { return default!; } }
		public new virtual global::System.Boolean CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
		public new virtual global::System.Boolean CanShowItemDropInUI() { return default!; }
		public new virtual global::System.String GetConditionDescription() { return default!; }
		global::System.String global::Terraria.GameContent.ItemDropRules.IProvideItemConditionDescription.GetConditionDescription() { return default!; }
		global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition.CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
		global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition.CanShowItemDropInUI() { return default!; }
	}
	public unsafe class FirstTimeKillingPlantera : tml::Terraria.GameContent.ItemDropRules.Conditions.FirstTimeKillingPlantera, global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition, global::Terraria.GameContent.ItemDropRules.IProvideItemConditionDescription {
		public FirstTimeKillingPlantera() : base() { }
		protected internal new virtual global::System.IntPtr Prototype { get { return default!; } }
		public new virtual global::System.Boolean CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
		public new virtual global::System.Boolean CanShowItemDropInUI() { return default!; }
		public new virtual global::System.String GetConditionDescription() { return default!; }
		global::System.String global::Terraria.GameContent.ItemDropRules.IProvideItemConditionDescription.GetConditionDescription() { return default!; }
		global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition.CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
		global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition.CanShowItemDropInUI() { return default!; }
	}
	public unsafe class MissingTwin : tml::Terraria.GameContent.ItemDropRules.Conditions.MissingTwin, global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition, global::Terraria.GameContent.ItemDropRules.IProvideItemConditionDescription {
		public MissingTwin() : base() { }
		protected internal new virtual global::System.IntPtr Prototype { get { return default!; } }
		public new virtual global::System.Boolean CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
		public new virtual global::System.Boolean CanShowItemDropInUI() { return default!; }
		public new virtual global::System.String GetConditionDescription() { return default!; }
		global::System.String global::Terraria.GameContent.ItemDropRules.IProvideItemConditionDescription.GetConditionDescription() { return default!; }
		global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition.CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
		global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition.CanShowItemDropInUI() { return default!; }
	}
	public unsafe class FrostMoonDropGatingChance : tml::Terraria.GameContent.ItemDropRules.Conditions.FrostMoonDropGatingChance, global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition, global::Terraria.GameContent.ItemDropRules.IProvideItemConditionDescription {
		public FrostMoonDropGatingChance() : base() { }
		protected internal new virtual global::System.IntPtr Prototype { get { return default!; } }
		public new virtual global::System.Boolean CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
		public new virtual global::System.Boolean CanShowItemDropInUI() { return default!; }
		public new virtual global::System.String GetConditionDescription() { return default!; }
		global::System.String global::Terraria.GameContent.ItemDropRules.IProvideItemConditionDescription.GetConditionDescription() { return default!; }
		global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition.CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
		global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition.CanShowItemDropInUI() { return default!; }
	}
	public unsafe class PumpkinMoonDropGatingChance : tml::Terraria.GameContent.ItemDropRules.Conditions.PumpkinMoonDropGatingChance, global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition, global::Terraria.GameContent.ItemDropRules.IProvideItemConditionDescription {
		public PumpkinMoonDropGatingChance() : base() { }
		protected internal new virtual global::System.IntPtr Prototype { get { return default!; } }
		public new virtual global::System.Boolean CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
		public new virtual global::System.Boolean CanShowItemDropInUI() { return default!; }
		public new virtual global::System.String GetConditionDescription() { return default!; }
		global::System.String global::Terraria.GameContent.ItemDropRules.IProvideItemConditionDescription.GetConditionDescription() { return default!; }
		global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition.CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
		global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition.CanShowItemDropInUI() { return default!; }
	}
}
public unsafe interface IProvideItemConditionDescription {
	public abstract global::System.String GetConditionDescription();
}
public unsafe interface IItemDropRuleChainAttempt {
	public abstract global::Terraria.GameContent.ItemDropRules.IItemDropRule get_RuleToChain();
	public abstract global::System.Boolean CanChainIntoRule(global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult parentResult);
	public abstract void ReportDroprates(global::System.Single personalDropRate, global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.DropRateInfo> drops, global::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed ratesInfo);
}
public unsafe struct ItemDropAttemptResult {
	private readonly tml::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult __v;
	internal tml::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult __Tml => __v;
	public ItemDropAttemptResult(tml::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult v) { this.__v = v; }
	public global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResultState State;
}
public unsafe class CommonCode {
	public static void DropItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info, global::System.Int32 item, global::System.Int32 stack, global::System.Boolean scattered) { }
	public static global::System.Int32 DropItem(global::Microsoft.Xna.Framework.Vector2 position, global::Terraria.DataStructures.IEntitySource entitySource, global::System.Int32 itemId, global::System.Int32 stack) { return default!; }
	public static void DropItem(global::BunnyLoader.Interop.DropRules.DropAttemptInfo info, global::System.Int32 item, global::System.Int32 stack, global::System.Boolean scattered) { }
}
public enum ItemDropAttemptResultState : global::System.Int32 {
	DoesntFillConditions = 0,
	FailedRandomRoll = 1,
	Success = 2,
	DidNotRunCode = 3,
}
public unsafe struct DropRateInfoChainFeed {
	private readonly tml::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed __v;
	internal tml::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed __Tml => __v;
	public DropRateInfoChainFeed(tml::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed v) { this.__v = v; }
	public global::System.Single parentDroprateChance;
	public global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition> conditions;
	public DropRateInfoChainFeed(global::System.Single droprate) { }
}
public unsafe struct DropRateInfo {
	private readonly tml::Terraria.GameContent.ItemDropRules.DropRateInfo __v;
	internal tml::Terraria.GameContent.ItemDropRules.DropRateInfo __Tml => __v;
	public DropRateInfo(tml::Terraria.GameContent.ItemDropRules.DropRateInfo v) { this.__v = v; }
	public global::System.Int32 itemId;
	public global::System.Int32 stackMin;
	public global::System.Int32 stackMax;
	public global::System.Single dropRate;
	public global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition> conditions;
	public DropRateInfo(global::System.Int32 itemId, global::System.Int32 stackMin, global::System.Int32 stackMax, global::System.Single dropRate, global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition> conditions) { this.itemId = itemId; this.stackMin = stackMin; this.stackMax = stackMax; this.dropRate = dropRate; this.conditions = conditions; }
}
public unsafe class DropOneByOne : tml::Terraria.GameContent.ItemDropRules.DropOneByOne, global::Terraria.GameContent.ItemDropRules.IItemDropRule, global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule {
	public unsafe struct Parameters {
		private readonly tml::Terraria.GameContent.ItemDropRules.DropOneByOne.Parameters __v;
		internal tml::Terraria.GameContent.ItemDropRules.DropOneByOne.Parameters __Tml => __v;
		public Parameters(tml::Terraria.GameContent.ItemDropRules.DropOneByOne.Parameters v) { this.__v = v; }
		public global::System.Int32 ChanceNumerator;
		public global::System.Int32 ChanceDenominator;
		public global::System.Int32 MinimumItemDropsCount;
		public global::System.Int32 MaximumItemDropsCount;
		public global::System.Int32 MinimumStackPerChunkBase;
		public global::System.Int32 MaximumStackPerChunkBase;
		public global::System.Int32 BonusMinDropsPerChunkPerPlayer;
		public global::System.Int32 BonusMaxDropsPerChunkPerPlayer;
	}
	public DropOneByOne(global::System.Int32 itemId, global::Terraria.GameContent.ItemDropRules.DropOneByOne.Parameters parameters) : base((global::System.Int32)itemId, (tml::Terraria.GameContent.ItemDropRules.DropOneByOne.Parameters)default!) { }
	protected internal new virtual global::System.IntPtr Prototype { get { return default!; } }
	public new virtual global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt> ChainedRules { get { return default!; } set { } }
	public new virtual global::System.Boolean CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	public new virtual global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	public new virtual void ReportDroprates(global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.DropRateInfo> drops, global::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed feed) { }
	global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt> global::Terraria.GameContent.ItemDropRules.IItemDropRule.get_ChainedRules() { return default!; }
	global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRule.CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	void global::Terraria.GameContent.ItemDropRules.IItemDropRule.ReportDroprates(global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.DropRateInfo> drops, global::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed ratesInfo) { }
	global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult global::Terraria.GameContent.ItemDropRules.IItemDropRule.TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	global::System.Boolean global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule.get_UsesNativeImplementation() { return default!; }
	global::System.IntPtr global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule.get_Prototype() { return default!; }
}
public unsafe class NativeDropRule : global::Terraria.GameContent.ItemDropRules.IItemDropRule, global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule {
	public NativeDropRule() { }
	public NativeDropRule(global::System.IntPtr pointer, global::System.Type nativeType) { }
	public NativeDropRule(global::BunnyLoader.Interop.GameHandle root, global::System.Type nativeType) { }
	public virtual global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt> get_ChainedRules() { return default!; }
	protected virtual void set_ChainedRules(global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt> @value) { }
	public virtual global::System.Boolean CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	public virtual global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	public virtual void ReportDroprates(global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.DropRateInfo> drops, global::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed feed) { }
	global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt> global::Terraria.GameContent.ItemDropRules.IItemDropRule.get_ChainedRules() { return default!; }
	global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRule.CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	void global::Terraria.GameContent.ItemDropRules.IItemDropRule.ReportDroprates(global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.DropRateInfo> drops, global::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed ratesInfo) { }
	global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult global::Terraria.GameContent.ItemDropRules.IItemDropRule.TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	global::System.Boolean global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule.get_UsesNativeImplementation() { return default!; }
	global::System.IntPtr global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule.get_Prototype() { return default!; }
}
public unsafe class OneFromOptionsNotScaledWithLuckDropRule : tml::Terraria.GameContent.ItemDropRules.OneFromOptionsNotScaledWithLuckDropRule, global::Terraria.GameContent.ItemDropRules.IItemDropRule, global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule {
	public OneFromOptionsNotScaledWithLuckDropRule(global::System.Int32 chanceDenominator, global::System.Int32 chanceNumerator, global::System.Int32[] options) : base((global::System.Int32)chanceDenominator, (global::System.Int32)chanceNumerator, (global::System.Int32[])options) { }
	public global::System.Int32[] get_dropIds() { return default!; }
	public ref global::System.Int32 get_chanceDenominator() { return ref __r1278356525; }
	public ref global::System.Int32 get_chanceNumerator() { return ref __r907793726; }
	protected internal new virtual global::System.IntPtr Prototype { get { return default!; } }
	public new virtual global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt> ChainedRules { get { return default!; } set { } }
	public new virtual global::System.Boolean CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	public new virtual global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	public new virtual void ReportDroprates(global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.DropRateInfo> drops, global::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed feed) { }
	global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt> global::Terraria.GameContent.ItemDropRules.IItemDropRule.get_ChainedRules() { return default!; }
	global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRule.CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	void global::Terraria.GameContent.ItemDropRules.IItemDropRule.ReportDroprates(global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.DropRateInfo> drops, global::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed ratesInfo) { }
	global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult global::Terraria.GameContent.ItemDropRules.IItemDropRule.TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	global::System.Boolean global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule.get_UsesNativeImplementation() { return default!; }
	global::System.IntPtr global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule.get_Prototype() { return default!; }
	private static global::System.Int32 __r1278356525;
	private static global::System.Int32 __r907793726;
}
public unsafe struct ItemDropDatabase : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.ItemDropRules.ItemDropDatabase __v;
	internal tml::Terraria.GameContent.ItemDropRules.ItemDropDatabase __Tml => __v;
	public ItemDropDatabase(tml::Terraria.GameContent.ItemDropRules.ItemDropDatabase v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public ItemDropDatabase(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRule> GetRulesForNPCID(global::System.Int32 npcNetId, global::System.Boolean includeGlobalDrops) { return default!; }
	public void RegisterToNPCNetId(global::System.Int32 netId, global::Terraria.GameContent.ItemDropRules.IItemDropRule rule) { }
	public void RegisterToNPCNetId(global::System.Int32 npcNetId, global::BunnyLoader.Interop.DropRules.IItemDropRule entry) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe class CommonDropNotScalingWithLuck : tml::Terraria.GameContent.ItemDropRules.CommonDropNotScalingWithLuck, global::Terraria.GameContent.ItemDropRules.IItemDropRule, global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule {
	public CommonDropNotScalingWithLuck(global::System.Int32 itemId, global::System.Int32 chanceDenominator, global::System.Int32 amountDroppedMinimum, global::System.Int32 amountDroppedMaximum) : base((global::System.Int32)itemId, (global::System.Int32)chanceDenominator, (global::System.Int32)amountDroppedMinimum, (global::System.Int32)amountDroppedMaximum) { }
	public CommonDropNotScalingWithLuck(global::System.Int32 itemId, global::System.Int32 chanceDenominator, global::System.Int32 chanceNumerator, global::System.Int32 amountDroppedMinimum, global::System.Int32 amountDroppedMaximum) : base((global::System.Int32)itemId, (global::System.Int32)chanceDenominator, (global::System.Int32)amountDroppedMinimum, (global::System.Int32)amountDroppedMaximum) { }
	protected internal new virtual global::System.IntPtr Prototype { get { return default!; } }
	public new virtual ref global::System.Int32 itemId { get { return ref __g90117786; } }
	public new virtual ref global::System.Int32 chanceDenominator { get { return ref __g881622509; } }
	public new virtual ref global::System.Int32 amountDroppedMinimum { get { return ref __g1712119654; } }
	public new virtual ref global::System.Int32 amountDroppedMaximum { get { return ref __g179436236; } }
	public new virtual ref global::System.Int32 chanceNumerator { get { return ref __g2071385154; } }
	public new virtual global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt> ChainedRules { get { return default!; } set { } }
	public new virtual global::System.Boolean CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	public new virtual global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	public new virtual void ReportDroprates(global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.DropRateInfo> drops, global::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed ratesInfo) { }
	global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt> global::Terraria.GameContent.ItemDropRules.IItemDropRule.get_ChainedRules() { return default!; }
	global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRule.CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	void global::Terraria.GameContent.ItemDropRules.IItemDropRule.ReportDroprates(global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.DropRateInfo> drops, global::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed ratesInfo) { }
	global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult global::Terraria.GameContent.ItemDropRules.IItemDropRule.TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	global::System.Boolean global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule.get_UsesNativeImplementation() { return default!; }
	global::System.IntPtr global::Terraria.GameContent.ItemDropRules.IUpstreamNativeRule.get_Prototype() { return default!; }
	private static global::System.Int32 __g90117786;
	private static global::System.Int32 __g881622509;
	private static global::System.Int32 __g1712119654;
	private static global::System.Int32 __g179436236;
	private static global::System.Int32 __g2071385154;
}
public unsafe class AlwaysAtleastOneSuccessDropRule : tml::Terraria.GameContent.ItemDropRules.AlwaysAtleastOneSuccessDropRule, global::Terraria.GameContent.ItemDropRules.IItemDropRule, global::Terraria.GameContent.ItemDropRules.INestedItemDropRule {
	public global::Terraria.GameContent.ItemDropRules.IItemDropRule[] rules;
	public AlwaysAtleastOneSuccessDropRule(global::Terraria.GameContent.ItemDropRules.IItemDropRule[] rules) : base((tml::Terraria.GameContent.ItemDropRules.IItemDropRule[])default!) { }
	global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRuleChainAttempt> global::Terraria.GameContent.ItemDropRules.IItemDropRule.get_ChainedRules() { return default!; }
	global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRule.CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	void global::Terraria.GameContent.ItemDropRules.IItemDropRule.ReportDroprates(global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.DropRateInfo> drops, global::Terraria.GameContent.ItemDropRules.DropRateInfoChainFeed ratesInfo) { }
	global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult global::Terraria.GameContent.ItemDropRules.IItemDropRule.TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult global::Terraria.GameContent.ItemDropRules.INestedItemDropRule.TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info, global::Terraria.GameContent.ItemDropRules.ItemDropRuleResolveAction resolveAction) { return default!; }
}
public unsafe class On_CommonCode {
	public unsafe delegate void orig_ModifyItemDropFromNPC(global::Terraria.NPC npc, global::System.Int32 itemIndex);
	public unsafe delegate void hook_ModifyItemDropFromNPC(global::Terraria.GameContent.ItemDropRules.On_CommonCode.orig_ModifyItemDropFromNPC orig, global::Terraria.NPC npc, global::System.Int32 itemIndex);
	public static void add_ModifyItemDropFromNPC(global::Terraria.GameContent.ItemDropRules.On_CommonCode.hook_ModifyItemDropFromNPC @value) { }
}
public unsafe interface INestedItemDropRule {
	public abstract global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult TryDroppingItem(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info, global::Terraria.GameContent.ItemDropRules.ItemDropRuleResolveAction resolveAction);
}
public unsafe interface IUpstreamNativeRule {
	public abstract global::System.Boolean get_UsesNativeImplementation();
	public abstract global::System.IntPtr get_Prototype();
}
public unsafe class NativeDropCondition : global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition, global::Terraria.GameContent.ItemDropRules.IProvideItemConditionDescription {
	public NativeDropCondition(global::System.IntPtr pointer, global::System.Type nativeType) { }
	global::System.String global::Terraria.GameContent.ItemDropRules.IProvideItemConditionDescription.GetConditionDescription() { return default!; }
	global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition.CanDrop(global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info) { return default!; }
	global::System.Boolean global::Terraria.GameContent.ItemDropRules.IItemDropRuleCondition.CanShowItemDropInUI() { return default!; }
}
public unsafe delegate global::Terraria.GameContent.ItemDropRules.ItemDropAttemptResult ItemDropRuleResolveAction(global::Terraria.GameContent.ItemDropRules.IItemDropRule rule, global::Terraria.GameContent.ItemDropRules.DropAttemptInfo info);
}

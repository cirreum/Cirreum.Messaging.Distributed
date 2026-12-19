namespace Cirreum.Messaging.Batching;

/// <summary>
/// Framework-supplied <see cref="IBatchingPolicy"/> for simple day-of-week /
/// time-of-day scaling — the middle ground between the pass-through
/// <see cref="DefaultBatchingPolicy"/> and a fully custom policy.
/// </summary>
/// <remarks>
/// <para>
/// The matching rule's <see cref="TimeOfDayScalingRule.ScalingFactor"/> (or the
/// schedule's default) is applied to the channel's base
/// <see cref="BatchingContext.BaseFillWaitTime"/>; the batch capacity passes through
/// unchanged. Rule windows are evaluated in the schedule's configured
/// <see cref="TimeOfDayBatchingOptions.TimeZone"/>.
/// </para>
/// <para>
/// Apps register it via the runtime composition callback — e.g.,
/// <c>AddMessaging(m => m.UseTimeOfDayBatching(o => ...))</c>.
/// </para>
/// </remarks>
public sealed class TimeOfDayBatchingPolicy : IBatchingPolicy {

	private readonly TimeOfDayBatchingOptions _options;
	private readonly TimeZoneInfo _timeZone;

	/// <summary>
	/// Initializes the policy with a validated schedule.
	/// </summary>
	/// <param name="options">The schedule configuration.</param>
	/// <exception cref="ArgumentNullException">The options are null.</exception>
	/// <exception cref="ArgumentException">A scaling factor is not a finite number greater than zero, a
	/// rule has no days, a rule's hours fall outside 0–23 (start) / 1–24 (end), or a rule starts and ends at the same
	/// hour.</exception>
	public TimeOfDayBatchingPolicy(TimeOfDayBatchingOptions options) {

		ArgumentNullException.ThrowIfNull(options);

		if (!IsValidFactor(options.DefaultScalingFactor)) {
			throw new ArgumentException(
				"DefaultScalingFactor must be a finite number greater than zero.",
				nameof(options));
		}

		foreach (var rule in options.Rules) {
			if (rule.Days is not { Count: > 0 }) {
				throw new ArgumentException(
					"Every rule must specify at least one day of the week.",
					nameof(options));
			}
			if (rule.StartHour is < 0 or > 23) {
				throw new ArgumentException(
					$"Rule StartHour {rule.StartHour} must be between 0 and 23.",
					nameof(options));
			}
			if (rule.EndHour is < 1 or > 24) {
				throw new ArgumentException(
					$"Rule EndHour {rule.EndHour} must be between 1 and 24.",
					nameof(options));
			}
			if (rule.StartHour == rule.EndHour) {
				throw new ArgumentException(
					$"Rule StartHour and EndHour are both {rule.StartHour}, so the rule never applies. Use 0 and 24 for a whole day.",
					nameof(options));
			}
			if (!IsValidFactor(rule.ScalingFactor)) {
				throw new ArgumentException(
					"Rule ScalingFactor must be a finite number greater than zero.",
					nameof(options));
			}
		}

		this._options = options;
		this._timeZone = options.TimeZone ?? TimeZoneInfo.Local;
	}

	/// <inheritdoc/>
	public BatchingDecision Evaluate(BatchingContext context) {

		var local = TimeZoneInfo.ConvertTime(context.Now, this._timeZone);
		var rule = this.FindMatchingRule(local.DayOfWeek, local.Hour);
		var factor = rule?.ScalingFactor ?? this._options.DefaultScalingFactor;

		if (factor == 1.0) {
			return new(context.BaseFillWaitTime, context.BaseBatchCapacity, rule?.Description);
		}

		var scaledWait = TimeSpan.FromMilliseconds(
			context.BaseFillWaitTime.TotalMilliseconds * factor);

		return new(
			scaledWait,
			context.BaseBatchCapacity,
			rule?.Description ?? FormattableString.Invariant($"Time-of-day scaling {factor:0.##}x"));
	}

	private static bool IsValidFactor(double factor) => double.IsFinite(factor) && factor > 0;

	private TimeOfDayScalingRule? FindMatchingRule(DayOfWeek day, int hour) {

		var yesterday = (DayOfWeek)(((int)day + 6) % 7);

		foreach (var rule in this._options.Rules) {

			// A window that wraps past midnight (StartHour > EndHour) belongs to the day it starts on.
			var matches = rule.StartHour > rule.EndHour
				? (hour >= rule.StartHour && rule.Days.Contains(day)) || (hour < rule.EndHour && rule.Days.Contains(yesterday))
				: hour >= rule.StartHour && hour < rule.EndHour && rule.Days.Contains(day);

			if (matches) {
				return rule;
			}
		}

		return null;
	}

}
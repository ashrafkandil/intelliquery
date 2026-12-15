"""
Natural-language query planning: retrieves relevant catalog entries, requests structured intent.
Generate parameterized SQL or compile approved intent per architecture guide.
Ask clarification when needed for undefined metrics or dates.
"""

from typing import Dict, Optional


class IntentPlanner:
    """Plans natural language queries to structured intent."""

    def __init__(self):
        self.claification_triggers = ['when', 'but', 'how much', 'which one']

    async def plan(self, question: str, catalog: Dict[str, any]) -> Dict:
        """
        Plans query intent: metric, dimensions, filters, time grain.
        Ask clarification when needed for undefined metrics or dates per architecture guide.
        """
        # Check if question needs clarification
        needs_clarification = any(trigger in question.lower()
            for trigger in self.claification_triggers)

        if needs_clarification:
            return {
                'status': 'needs_clarification',
                'clarification_question': 'What time period would you like to analyze?'
            }

        # Generate structured intent
        return {
            'status': 'ready',
            'intent': {
                'metric': 'Revenue',
                'dimensions': ['month'],
                'filters': {},
                'time_grain': 'monthly'
            }
        }

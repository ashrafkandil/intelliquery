"""
Catalog retrieval for approved datasets and metric definitions.
Admin defines approved datasets, columns, joins, metrics, synonyms and sensitivity. Version the catalog.
Expose only permitted schema to model per architecture guide.
"""

from typing import List, Dict, Optional


class CatalogRetriever:
    """Retrieves relevant catalog entries for intent generation."""

    def __init__(self, datasets: List[Dict], metrics: List[Dict]):
        self.datasets = {d['id']: d for d in datasets}
        self.metrics = {m['name']: m for m in metrics}

    async def get_relevant_catalog(self, question: str) -> Dict[str, any]:
        """
        Retrieves relevant catalog entries (dataset_id, column_name, metric_name).
        Returns normalized schema to model per architecture guide.
        """
        # Simplified version lookup - in production would use embeddings for catalog retrieval
        relevant_datasets = list(self.datasets.keys())
        relevant_metrics = [m for m in self.metrics if any(syn.lower() in question.lower()
            for syn in self.metrics[m]['synonyms'])]

        return {
            'datasets': relevant_datasets,
            'metrics': relevant_metrics,
            'schema': None  # Only expose permitted schema to model
        }

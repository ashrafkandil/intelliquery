import { queryController } from '@src/api/queryController';

export async function handlePlan(req: Request, res: Response) {
  const { question } = await req.json();
  const plan = await queryController.handlePlan(question);
  res.json(plan);
}

export async function handleExecute(req: Request, res: Response) {
  const { planId } = await req.json();
  const result = await queryController.handleExecute(planId);
  res.json(result);
}

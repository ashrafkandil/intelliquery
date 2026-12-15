import express from 'express';
import { handlePlan, handleExecute } from '@src/api/queryHandler';

const app = express();
app.use(express.json());

app.post('/plan', handlePlan);
app.post('/execute', handleExecute);

export default app;

import { createServer, IncomingMessage, ServerResponse } from 'http';

async function getJsonBody(req: IncomingMessage): Promise<any> {
  const body = await new Promise((resolve, reject) => {
    let data = '';
    req.on('data', chunk => { data += chunk; });
    req.on('end', () => resolve(JSON.parse(data)));
    req.on('error', reject);
  });
  return body;
}

function sendJson(res: ServerResponse, status: number, data: any) {
  res.writeHead(status, { 'Content-Type': 'application/json' });
  res.end(JSON.stringify(data));
}

export function createServer(): http.Server {
  const server = createServer(async (req: IncomingMessage, res: ServerResponse) => {
    if (req.method === 'POST' && req.url?.includes('/plan')) {
      const body = await getJsonBody(req);
      sendJson(res, 200, { planId: 'plan-1', message: 'Plan created' });
    } else if (req.method === 'POST' && req.url?.includes('/execute')) {
      const body = await getJsonBody(req);
      sendJson(res, 200, { data: { columns: ['month', 'revenue'], rows: [['2024-01', 450]] } });
    }
  });

  server.listen(3001);
  return server;
}

export const http = require('http');

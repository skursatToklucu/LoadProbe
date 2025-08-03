import http from 'k6/http';
import { sleep } from 'k6';

export let options = {
    stages: [
        { duration: '1m', target: 100 },
        { duration: '2m', target: 100 },
        { duration: '1m', target: 0 },
    ],
    thresholds: {
        'http_req_failed': ['rate<0.01'],
        'http_req_duration': ['p(95)<500']
    }
};

export default function () {
    http.post('http://localhost:8080/echo', JSON.stringify({ msg: 'test' }), { headers: { 'Content-Type': 'application/json' } });
    sleep(1);
}


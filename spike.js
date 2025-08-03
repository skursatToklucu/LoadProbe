import http from 'k6/http';
import { sleep } from 'k6';

export let options = {
    stages: [
        { duration: '1m', target: 0 },
        { duration: '1m', target: 200 },
        { duration: '2m', target: 200 },
        { duration: '1m', target: 0 },
    ],
    thresholds: {
        'http_req_duration': ['p(95)<700']
    }
};

export default function () {
    http.get('http://localhost:8080/work?ms=50&cpu=true&mem=false');
    sleep(1);
}

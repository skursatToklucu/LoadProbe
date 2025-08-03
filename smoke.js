import http from 'k6/http';
import { sleep } from 'k6';

export let options = {
    vus: 10,
    duration: '30s',
    thresholds: {
        'http_req_duration': ['p(95)<300']
    }
};

export default function () {
    http.get('http://localhost:8080/health');
    sleep(1);
}

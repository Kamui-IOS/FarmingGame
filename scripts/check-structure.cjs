// File này kiểm tra cấu trúc thư mục của dự án FarmingGame.

const fs = require('fs');
const path = require('path');

const projectRoot = path.resolve(__dirname, '..'); // Thư mục gốc của dự án

const expectedStructure = {
    '.github': ['agents', 'hooks', 'instructions', 'prompts', 'skills'],
    'app': ['README.md'],
    'assets': ['README.md'],
    'design': ['README.md'],
    'docs': [
        'agents',
        'architecture',
        'decisions',
        'notes',
        'plans',
        'product',
        'release',
        'research',
        'templates',
        'testing',
        'status.md'
    ],
    'scripts': ['check-structure.cjs', 'tasks.sh', 'README.md'],
    'AGENTS.md': null,
    'README.md': null
};

function checkStructure(dir, structure) {
    const items = fs.readdirSync(dir);
    const missingItems = [];
    const keys = Array.isArray(structure) ? structure : Object.keys(structure);

    for (const item of keys) {
        if (!items.includes(item)) {
            missingItems.push(item);
        } else if (!Array.isArray(structure)) {
            const itemPath = path.join(dir, item);
            const stats = fs.statSync(itemPath);
            if (stats.isDirectory()) {
                const subItems = structure[item];
                if (subItems) {
                    checkStructure(itemPath, subItems);
                }
            }
        }
    }

    if (missingItems.length > 0) {
        console.log(`Thiếu các mục sau trong thư mục ${dir}: ${missingItems.join(', ')}`);
        process.exitCode = 1;
    }
}

checkStructure(projectRoot, expectedStructure);
